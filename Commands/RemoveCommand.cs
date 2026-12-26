using System.CommandLine;

record RemoveCommand() : AppCommand(
    CommandName: "remove",
    Description: "Remove stored Twitch credentials",
    Action: Remove
)
{
    private static async Task<int> Remove(ParseResult parseResult)
    {
        CredentialStore.Delete();

        return ConsoleResponse.SuccessMessage("Removed locally stored twitch credential.");
    }
}