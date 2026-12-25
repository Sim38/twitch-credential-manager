using System.Text.Json;

public class TwitchCredential
{
    public TwitchUser TwitchUser {get; set;}
    public string AccessToken {get; set;}
    public string RefreshToken {get; set;}
    public string[] Scope {get; set;}
    public string TokenType {get; set;}

    public DateTimeOffset ExpiresAt {get; set;}
    public bool IsExpired => DateTimeOffset.UtcNow > ExpiresAt.AddMinutes(-2); 

    public TwitchCredential(){ }

    public TwitchCredential(TwitchUser twitchUser, TwitchToken token)
    {
        TwitchUser = twitchUser;
        AccessToken = token.AccessToken;
        RefreshToken = token.RefreshToken;
        Scope = token.Scope;
        TokenType = token.TokenType;
        ExpiresAt = DateTime.UtcNow.AddSeconds(token.ExpiresIn);
    }
}