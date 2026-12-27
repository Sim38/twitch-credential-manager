using System.CommandLine;

record RefreshCommand() : AppCommand(
    CommandName: "refresh",
    Description: "Refresh Twitch OAuth credentials",
    Action: Refresh
){
    private static async Task<int> Refresh(ParseResult parseResult)
    {
        TwitchCredential? twitchCredential = CredentialStore.Get();

        if(twitchCredential == null){
            return ConsoleResponse.Error(ExitCode.CredentialNotFound, ErrorCode.CredentialNotFound, "Credential not found.");
        }

        await AuthenticationService.Refresh(twitchCredential.RefreshToken);

        return ConsoleResponse.SuccessMessage("Refreshed access token successfully.");
    }
}