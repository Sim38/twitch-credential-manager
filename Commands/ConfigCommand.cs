using System.CommandLine;

public static class ConfigCommand
{
    public static Command Build()
    {
        Command configCommand = new Command("config", "Manage application configuration")
        {
            BuildSetCommand(),
            BuildGetCommand(),
            BuildResetCommand()
        };

        return configCommand;
    }

    private static Command BuildSetCommand()
    {
        Command setCommand = new Command("set", "Set configuration value");
        Argument<string> settingArgument = new Argument<string>("setting");
        Argument<string> valueArgument = new Argument<string>("value");
        setCommand.Arguments.Add(settingArgument);
        setCommand.Arguments.Add(valueArgument);
        setCommand.SetAction(parseResult =>
        {
           string setting = parseResult.GetValue(settingArgument)!;
           string value = parseResult.GetValue(valueArgument)!;

           return Set(setting, value);
        });

        return setCommand;
    }

    private static int Set(string setting, string value)
    {
        switch (setting.ToLowerInvariant())
        {
            case "client_id":
                {
                    ConfigManager.AppConfig.ClientId = value;
                    break;    
                }

            case "http_port":
                {
                    if (!int.TryParse(value, out int port) || port is < 1 or > 65535)
                    {
                        return ConsoleResponse.Error(ExitCode.InvalidArguments, ErrorCode.InvalidArguments, "Invalid HTTP Port. HTTP Port must be between 1 and 65535.");
                    }

                    ConfigManager.AppConfig.HttpPort = port;
                    break;
                }
            
            case "http_timeout":
                {
                    if (!int.TryParse(value, out int timeout) || timeout <= 0)
                    {                
                        return ConsoleResponse.Error(ExitCode.InvalidArguments, ErrorCode.InvalidArguments, "Invalid HTTP Timeout. HTTP Timeout must be more than 0.");
                    }

                    ConfigManager.AppConfig.HttpTimeout = timeout;
                    break;
                }

            default:
                {
                    return ConsoleResponse.Error(ExitCode.InvalidArguments, ErrorCode.InvalidArguments, $"Unknown setting: {setting}");
                }
        }

        ConfigManager.Save(ConfigManager.AppConfig);
        return ConsoleResponse.SuccessMessage("Credential updated successfully.");
    }

    private static Command BuildGetCommand()
    {
        Command getCommand = new Command("get", "Get configuration value");
        Argument<string?> settingArgument = new Argument<string?>("setting")
        {
            Arity = ArgumentArity.ZeroOrOne
        };
        getCommand.Arguments.Add(settingArgument);
        getCommand.SetAction(parseResult =>
        {
            string? setting = parseResult.GetValue(settingArgument);
            return Get(setting);

        });

        return getCommand;
    }

    private static int Get(string? setting)
    {

        if (setting == null)
        {
            Console.WriteLine(SerializationHelper.ToJson(new
            {
                client_id = ConfigManager.AppConfig.EffectiveClientId,
                http_port = ConfigManager.AppConfig.HttpPort,
                http_timeout = ConfigManager.AppConfig.HttpTimeout,
            }));
            return (int) ExitCode.Success;
        }

        switch (setting.ToLowerInvariant())
        {
            case "client_id":
                {
                    Console.WriteLine(SerializationHelper.ToJson(new {client_id = ConfigManager.AppConfig.EffectiveClientId}));
                    break;
                }
            
            case "http_port":
                {
                    Console.WriteLine(SerializationHelper.ToJson(new {http_port = ConfigManager.AppConfig.HttpPort}));
                    break;
                }

            case "http_timeout":
                {
                    Console.WriteLine(SerializationHelper.ToJson(new {http_timeout = ConfigManager.AppConfig.HttpTimeout}));
                    break;
                }

            default:
                {
                    return ConsoleResponse.Error(ExitCode.InvalidArguments, ErrorCode.InvalidArguments, $"Unknown setting: {setting}");
                }

        }

        return (int) ExitCode.Success;
    }

    private static Command BuildResetCommand()
    {
        Command resetCommand = new Command("reset", "Reset application configuration to default");
        resetCommand.SetAction(parseResult =>
        {
            ConfigManager.Save(new AppConfig());

            return ConsoleResponse.SuccessMessage("Credential reset successfully.");
        });

        return resetCommand;
    }
}