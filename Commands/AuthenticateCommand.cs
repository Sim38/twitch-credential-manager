using System.CommandLine;

record AuthenticateCommand() : AppCommand(
    CommandName: "authenticate",
    Description: "Authenticate with Twitch",
    Action: Authenticate
)
{
    private static async Task<int> Authenticate(ParseResult parseResult)
    {
        await AuthenticationService.Authenticate();

        return ConsoleResponse.SuccessMessage("Authentication successful.");
    }
}