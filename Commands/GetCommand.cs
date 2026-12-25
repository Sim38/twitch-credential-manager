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
            Console.Error.WriteLine("Credential not found.");
            return (int) ExitCode.CredentialNotFound;
        }

        Console.WriteLine(SerializationHelper.ToJson(twitchCredential));
        return (int) ExitCode.Succcess;
    }
};

