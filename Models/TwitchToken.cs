using System.Text.Json.Serialization;
public record TwitchToken(
    [property: JsonPropertyName("access_token")] string AccessToken,  
    [property: JsonPropertyName("expires_in")] int ExpiresIn,  
    [property: JsonPropertyName("refresh_token")] string RefreshToken,  
    [property: JsonPropertyName("scope")] string[] Scope,  
    [property: JsonPropertyName("token_type")] string TokenType  
);