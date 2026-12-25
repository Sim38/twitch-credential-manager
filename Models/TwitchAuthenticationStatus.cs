using System.Text.Json.Serialization;
using System.Text.Json;
using System.Security.Cryptography.X509Certificates;
public class AccessTokenStatus{
    public bool Valid { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }

    public AccessTokenStatus(bool valid, DateTimeOffset expiresAt)
    {
        Valid = valid;
        ExpiresAt = expiresAt;
    }
};

public class TwitchAuthenticationStatus
{
    public bool Authenticated {get; set;}
    public AccessTokenStatus? AccessTokenStatus {get; set;}
    public TwitchUser? TwitchUser {get; set;}


    public TwitchAuthenticationStatus(TwitchCredential? twitchCredential)
    {
        if(twitchCredential == null)
        {
            Authenticated = false;
            return;
        }

        Authenticated = true;
        AccessTokenStatus = new AccessTokenStatus(!twitchCredential.IsExpried, twitchCredential.ExpiresAt);
        TwitchUser = twitchCredential.TwitchUser;
    }
}

