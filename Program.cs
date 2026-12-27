using System.CommandLine;
using System.Security.Authentication;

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
    return ConsoleResponse.Error(ExitCode.InvalidArguments, ErrorCode.InvalidArguments, e.Message);
}
catch (ArgumentException)
{
    return (int) ExitCode.InvalidArguments;
}   
catch (AuthenticationException e)
{
    return ConsoleResponse.Error(ExitCode.AuthenticationError, ErrorCode.AuthenticationError, e.Message);
}
catch (HttpRequestException e)
{
    return ConsoleResponse.Error(ExitCode.AuthenticationError, ErrorCode.AuthenticationError, e.Message);
}
catch (IOException e)
{
    return ConsoleResponse.Error(ExitCode.PortAlreadyInUse, ErrorCode.PortAlreadyInUse, e.Message);
}
catch (Exception e)
{
    return ConsoleResponse.Error(ExitCode.GeneralError, ErrorCode.GeneralError, e.Message);
}