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
            Console.Error.WriteLine("Credential not found.");
            return (int) ExitCode.CredentialNotFound;
        }

        await AuthenticationService.Refresh(twitchCredential.RefreshToken);

        Console.WriteLine("success");
        return (int) ExitCode.Succcess;
    }
}