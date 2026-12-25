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

        Console.WriteLine("success");
        return (int) ExitCode.Succcess;
    }
}