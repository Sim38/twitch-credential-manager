public static class ArgumentParser
{
    public static async Task Parse(string[] args)
    {
        if (args.Length == 0)
        {
            throw new ArgumentException();
        }

        string command = args[0];

        switch (command)
        {
            case "-v":
            case "--version":
            {
                VersionCommand.Execute();
                Environment.ExitCode = (int) ExitCode.Succcess;
                break;
            }

            case "get":
            {    
                TwitchCredential? twitchCredential = await CredentialStore.GetValidCredential();

                if(twitchCredential == null){
                    Console.Error.WriteLine("Credential not found.");
                    Environment.ExitCode = (int) ExitCode.CredentialNotFound;
                    return;
                }

                Console.WriteLine(SerializationHelper.ToJson(twitchCredential));
                Environment.ExitCode = (int) ExitCode.Succcess;
                break;
            }

            case "refresh":
            {    
                TwitchCredential? twitchCredential = CredentialStore.Get();

                if(twitchCredential == null){
                    Console.Error.WriteLine("Credential not found.");
                    Environment.ExitCode = (int) ExitCode.CredentialNotFound;
                    return;
                }

                await AuthenticationService.Refresh(twitchCredential.RefreshToken);

                Console.WriteLine("success");
                Environment.ExitCode = (int) ExitCode.Succcess;
                break;
            }

            case "authenticate":
            {
                await AuthenticationService.Login();

                Console.WriteLine("success");
                Environment.ExitCode = (int) ExitCode.Succcess;                
                break;
            }

             case "remove":
            {
                CredentialStore.Delete();

                Console.WriteLine("success");
                Environment.ExitCode = (int) ExitCode.Succcess;
                break;
            }

            case "status":
            {
                GetStatus();
                break;
            }

            default:
            {
                throw new ArgumentException();
            }
        }
    }

    private static void GetStatus()
    {
        TwitchCredential twitchCredential = CredentialStore.Get();
        var twitchAuthenticationStatus = new TwitchAuthenticationStatus(twitchCredential);

        Console.WriteLine(SerializationHelper.ToJson(twitchAuthenticationStatus));
        Environment.ExitCode = (int) ExitCode.Succcess;
        return;
    }
}

