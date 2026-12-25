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
                        Console.Error.WriteLine("Invalid HTTP Port");
                        return (int) ExitCode.InvalidArguments;
                    }

                    ConfigManager.AppConfig.HttpPort = port;
                    break;
                }
            
            case "http_timeout":
                {
                    if (!int.TryParse(value, out int timeout) || timeout <= 0)
                    {
                        Console.Error.WriteLine("Invalid HTTP Timeout");
                        return (int) ExitCode.InvalidArguments;                        
                    }

                    ConfigManager.AppConfig.HttpTimeout = timeout;
                    break;
                }

            default:
                {
                    Console.Error.WriteLine($"Unknown setting: {setting}");
                    return (int)ExitCode.InvalidArguments;
                }
        }

        ConfigManager.Save(ConfigManager.AppConfig);
        Console.WriteLine("success");

        return (int) ExitCode.Succcess;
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
            return (int) ExitCode.Succcess;
        }

        switch (setting.ToLowerInvariant())
        {
            case "client_id":
                {
                    Console.WriteLine(ConfigManager.AppConfig.EffectiveClientId);
                    break;
                }
            
            case "http_port":
                {
                    Console.WriteLine(ConfigManager.AppConfig.HttpPort);
                    break;
                }

            case "http_timeout":
                {
                    Console.WriteLine(ConfigManager.AppConfig.HttpTimeout);
                    break;
                }

            default:
                {
                    Console.Error.WriteLine($"Unknown setting: {setting}");
                    return (int) ExitCode.InvalidArguments;
                }

        }

        return (int) ExitCode.Succcess;
    }

    private static Command BuildResetCommand()
    {
        Command resetCommand = new Command("reset", "Reset application configuration to default");
        resetCommand.SetAction(parseResult =>
        {
            ConfigManager.Save(new AppConfig());
            
            Console.WriteLine("success");
            return (int) ExitCode.Succcess;
        });

        return resetCommand;
    }
}