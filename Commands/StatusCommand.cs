using System.CommandLine;

record StatusCommand() : AppCommand(
    CommandName: "status",
    Description: "Check Twitch authentication status",
    Action: Status
)
{
    private static async Task<int> Status(ParseResult parseResult)
    {
        TwitchCredential? twitchCredential = CredentialStore.Get();
        var twitchAuthenticationStatus = new TwitchAuthenticationStatus(twitchCredential);

        Console.WriteLine(SerializationHelper.ToJson(twitchAuthenticationStatus));
        return (int) ExitCode.Succcess;
    }
}