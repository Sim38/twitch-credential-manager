using System.CommandLine;

try
{
    ConfigManager.Initialize();
    
    AppCommand [] allCommands = [
        new GetCommand(),
        new RefreshCommand(),
        new AuthenticateCommand(),
        new RemoveCommand(),
        new StatusCommand()
    ];

    RootCommand rootCommand = new RootCommand("A Window CLI tool for managing Twitch's OAuth credentials");

    foreach(var appCommand in allCommands)
    {
        Command command = new Command(appCommand.CommandName, appCommand.Description);
        command.SetAction(appCommand.Action);
        rootCommand.Add(command);
    }
    rootCommand.Add(ConfigCommand.Build());

    ParseResult parseResult = rootCommand.Parse(args);

    if (parseResult.Errors.Count > 0)
    {
        await parseResult.InvokeAsync();
        return (int) ExitCode.InvalidArguments;
    }

    return await parseResult.InvokeAsync(new InvocationConfiguration
    {
        EnableDefaultExceptionHandler = false
    });
} 
catch (ArgumentOutOfRangeException e)
{
    Console.Error.WriteLine(e.Message);
    return (int) ExitCode.GeneralError;
}
catch (ArgumentException)
{
    return (int) ExitCode.InvalidArguments;
}   
catch (HttpRequestException e)
{
    Console.Error.WriteLine(e.Message);
    return (int) ExitCode.AuthenticationError;
}
catch (IOException e)
{
    Console.Error.WriteLine(e.Message);
    return (int) ExitCode.PortAlreadyInUse;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.Message);
    return (int) ExitCode.GeneralError;
}