using System.CommandLine;

public static class ConfigCommand
{
    public static Command Build()
    {
        Command configCommand = new Command("config", "Manage application configuration")
        {
            BuildGetCommand(),
            BuildSetCommand(),
            BuildResetCommand()
        };

        return configCommand;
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
        AppConfig currentAppConfig = new AppConfig(ConfigManager.AppConfig) {
            ClientId = ConfigManager.AppConfig.EffectiveClientId
        };

        if (setting == null)
        {
            Console.WriteLine(SerializationHelper.ToJson(currentAppConfig));
            return (int) ExitCode.Success;
        }

        string normalizedSetting = ToPascalCase(setting);

        var property = currentAppConfig.GetType().GetProperty(normalizedSetting);
        if(property == null)
        {
            return ConsoleResponse.Error(ExitCode.InvalidArguments, ErrorCode.InvalidArguments, $"Unknown setting: {setting}");
        }

        var value = property.GetValue(currentAppConfig);

        Console.WriteLine(SerializationHelper.ToJson(new Dictionary<string, object>{[property.Name] = value}));
        return (int) ExitCode.Success;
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

        string normalizedSetting = ToPascalCase(setting);

        var property = ConfigManager.AppConfig.GetType().GetProperty(normalizedSetting);
        if(property == null)
        {
            return ConsoleResponse.Error(ExitCode.InvalidArguments, ErrorCode.InvalidArguments, $"Unknown setting: {setting}");
        }

        object? convertedValue;
        
        // Check for Scopes (string[])
        if (property.PropertyType == typeof(string[]))
        {
            convertedValue = value.Split(
                " ",
                StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries
            );
        }
        else
        {
            convertedValue = Convert.ChangeType(value, property.PropertyType);
        }

        property.SetValue(ConfigManager.AppConfig, convertedValue);

        ConfigManager.Save(ConfigManager.AppConfig);
        return ConsoleResponse.SuccessMessage("Credential updated successfully.");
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

    public static string ToPascalCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return string.Concat(
            input.Split('-', StringSplitOptions.RemoveEmptyEntries)
                .Select(word => char.ToUpperInvariant(word[0]) + word.Substring(1))
        );
    }
}