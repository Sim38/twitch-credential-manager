try{
    await ArgumentParser.Parse(args);
} 
catch (ArgumentException)
{
    Console.Error.WriteLine("No command specified.\n\nUsage: twitch-manager <command>\n\nAvailable commands: get, refresh, authenticate, remove, status");
    Environment.ExitCode = (int) ExitCode.InvalidArguments;
    return;
}
catch (HttpRequestException e)
{
    Console.Error.WriteLine(e.Message);
    Environment.ExitCode = (int) ExitCode.AuthenticationError;
    return;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.Message);
    Environment.ExitCode = (int) ExitCode.GeneralError;
    return;
}