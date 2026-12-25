using System.Text.Json;
using Meziantou.Framework.Win32;

public static class CredentialStore
{
    private const string AppName = "TwitchCredentialManager";

    public static void Save(TwitchCredential twitchCredential)
    {
        CredentialManager.WriteCredential(
            applicationName: AppName,
            userName: twitchCredential.TwitchUser.Login,
            secret: SerializationHelper.ToJson(twitchCredential),
            persistence: CredentialPersistence.LocalMachine
        );
    }

    public static TwitchCredential? Get()
    {
        var credential = CredentialManager.ReadCredential(AppName);
        if (credential == null)
        {
            return null;
        }

        return SerializationHelper.FromJson<TwitchCredential>(credential.Password);
    }

    public static async Task<TwitchCredential?> GetValidCredential()
    {
        TwitchCredential? twitchCredential = Get();

        if(twitchCredential == null){
            return null;
        }

        if (twitchCredential.IsExpired)
        {
            await AuthenticationService.Refresh(twitchCredential.RefreshToken);
            twitchCredential = Get();
        }

        return twitchCredential;
    }

    public static void Delete()
    {
        CredentialManager.TryDeleteCredential(AppName);
    }
}