using System.Buffers.Text;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

public static class AuthenticationService
{

    private record TwitchTokenResponse(
      [property: JsonPropertyName("access_token")] string AccessToken,  
      [property: JsonPropertyName("expires_in")] int ExpiresIn,  
      [property: JsonPropertyName("refresh_token")] string RefreshToken,  
      [property: JsonPropertyName("scope")] string[] Scope,  
      [property: JsonPropertyName("token_type")] string TokenType  
    );
    private record TwitchUserResponse(
        [property: JsonPropertyName("data")] TwitchUser[] Data
    );


    private static readonly HttpClient client = new HttpClient();
    static string CLIENT_ID = ConfigManager.AppConfig.EffectiveClientId;
    static string REDIRECT_URI = $"https://localhost:{ConfigManager.AppConfig.HttpPort}";
    static int HTTP_TIMEOUT = ConfigManager.AppConfig.HttpTimeout;
    static string SCOPES = string.Join(" ", ConfigManager.AppConfig.Scopes);
    public static async Task Authenticate()
    {
        string verifier = GenerateVerifier();
        string challenge = GenerateChallenge(verifier);

        string authorizationCode = await GetAuthorizationCode(verifier, challenge);
        TwitchToken twitchToken = await GetAccessToken(verifier, authorizationCode);
        TwitchUser twitchUser = await GetTwitchUser(twitchToken.AccessToken);

        CredentialStore.Save(new TwitchCredential(twitchUser, twitchToken));
    }

    public static async Task Refresh(string refreshToken)
    {
        TwitchToken twitchToken = await RefreshAccessToken(refreshToken);
        TwitchUser twitchUser = await GetTwitchUser(twitchToken.AccessToken);

        CredentialStore.Save(new TwitchCredential(twitchUser, twitchToken));
    }

    private static async Task<TwitchUser> GetTwitchUser(string accessToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.twitch.tv/helix/users");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Headers.Add("Client-Id", CLIENT_ID);

        using HttpResponseMessage userResponse = await client.SendAsync(request);
        userResponse.EnsureSuccessStatusCode();

        TwitchUserResponse twitchUserResponse = await userResponse.Content.ReadFromJsonAsync<TwitchUserResponse>() ?? throw new Exception("Failed to retrieve Twitch User.");
        TwitchUser twitchUser = twitchUserResponse.Data.FirstOrDefault() ?? throw new Exception("Failed to retrieve Twitch User.");

        return twitchUser;
    }
    private static async Task<TwitchToken> GetAccessToken(string verifier, string authorizationCode)
    {
        var values = new Dictionary<string, string>
        {
            { "client_id", CLIENT_ID },
            { "code", authorizationCode },
            { "code_verifier", verifier },
            { "grant_type", "authorization_code" },
            { "redirect_uri", REDIRECT_URI },
        };

        var content = new FormUrlEncodedContent(values);

        var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);

        if (!response.IsSuccessStatusCode)
        {
            string errorBody = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Error getting Twitch Access Token ({(int)response.StatusCode}): {errorBody}.");
        }

        TwitchTokenResponse tokenResponse = await response.Content.ReadFromJsonAsync<TwitchTokenResponse>() ?? throw new Exception("Failed to retrieve Twitch Access Token.");

        var twitchToken = new TwitchToken(
            AccessToken: tokenResponse.AccessToken,
            ExpiresIn: tokenResponse.ExpiresIn,
            RefreshToken: tokenResponse.RefreshToken,
            Scope: tokenResponse.Scope,
            TokenType: tokenResponse.TokenType
        );

        return twitchToken;
    }

    private static async Task<TwitchToken> RefreshAccessToken(string refreshToken)
    {
        var values = new Dictionary<string, string>
        {
            { "client_id", CLIENT_ID },
            { "grant_type", "refresh_token" },
            { "refresh_token", refreshToken },
        };

        var content = new FormUrlEncodedContent(values);
        var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);

        if (!response.IsSuccessStatusCode)
        {
            string errorBody = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Error refreshing Twitch Access Token ({(int)response.StatusCode}): {errorBody}.");
        }

        TwitchTokenResponse tokenResponse = await response.Content.ReadFromJsonAsync<TwitchTokenResponse>() ?? throw new Exception("Failed to refresh Twitch Access Token.");

        var twitchToken = new TwitchToken(
            AccessToken: tokenResponse.AccessToken,
            ExpiresIn: tokenResponse.ExpiresIn,
            RefreshToken: tokenResponse.RefreshToken,
            Scope: tokenResponse.Scope,
            TokenType: tokenResponse.TokenType
        );

        return twitchToken;
    }

    private static async Task<string> GetAuthorizationCode(string verifier, string challenge)
    {
        var codeReceived = new TaskCompletionSource<string>();
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();

        var app = builder.Build();
        app.Urls.Add(REDIRECT_URI);
        app.MapGet("/", async (HttpRequest request) =>
        {
            string? authorizationCode = request.Query["code"];

            if (!string.IsNullOrEmpty(authorizationCode))
            {
                codeReceived.TrySetResult(authorizationCode);

                string htmlSuccess = await File.ReadAllTextAsync("wwwroot/auth-success.html");
                return Results.Content(htmlSuccess, "text/html");
            }

            codeReceived.TrySetException(new AuthenticationException("Missing authorization code."));

            string htmlFailure = await File.ReadAllTextAsync("wwwroot/auth-failure.html");
            return Results.Content(htmlFailure, "text/html", statusCode: StatusCodes.Status400BadRequest);
        });

        await app.StartAsync();

        try{
            string url = GenerateUrl(challenge);
            RedirectURL(url);
            return await codeReceived.Task.WaitAsync(TimeSpan.FromSeconds(HTTP_TIMEOUT));
        }
        finally
        {
            await app.StopAsync();
            await app.DisposeAsync();
        }
    }

    private static string GenerateVerifier()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~";
        int randomNumber = RandomNumberGenerator.GetInt32(43, 129);
        string codeVerifier = RandomNumberGenerator.GetString(chars, randomNumber);

        return codeVerifier;
    }

    private static string GenerateChallenge(string verifier)
    {
        byte[] codeVerifierBytes = Encoding.UTF8.GetBytes(verifier);
        byte[] codeVerifierHashBytes = SHA256.HashData(codeVerifierBytes);
        string base64UrlEncoding = Base64Url.EncodeToString(codeVerifierHashBytes);

        return base64UrlEncoding;
    }

    private static string GenerateUrl(string challenge)
    {
        string url = $"https://id.twitch.tv/oauth2/authorize" +
                "?response_type=code" +
                $"&client_id={CLIENT_ID}" +
                $"&redirect_uri={REDIRECT_URI}" +
                $"&scope={SCOPES}" +
                $"&code_challenge={challenge}" +
                $"&code_challenge_method=S256";
        return url;
    }

    private static void RedirectURL(string url)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    }
}