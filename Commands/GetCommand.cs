using System.CommandLine;

record GetCommand() : AppCommand(
    CommandName: "get", 
    Description: "Retrieve Twitch OAuth credentials", 
    Action: Get
)
{
    private static async Task<int> Get(ParseResult parseResult)
    {
        TwitchCredential? twitchCredential = await CredentialStore.GetValidCredential();

        if(twitchCredential == null){
            return ConsoleResponse.Error(ExitCode.CredentialNotFound, ErrorCode.CredentialNotFound, "Credential not found.");
        }

        Console.WriteLine(SerializationHelper.ToJson(twitchCredential));
        return (int) ExitCode.Success;
    }
};

