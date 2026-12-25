public static class ConfigManager
{

    private static readonly string ConfigDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "TwitchCredentialManager"
    );

    private static readonly string ConfigPath = Path.Combine(
        ConfigDirectory,
        "config.json"
    );
    public static AppConfig AppConfig {get; private set;}

    public static AppConfig Initialize()
    {  
       AppConfig = Load();
       return AppConfig;
    }

    public static AppConfig Load()
    {
        Directory.CreateDirectory(ConfigDirectory);

        if (!File.Exists(ConfigPath))
        {
            AppConfig appConfig = new AppConfig();
            Save(appConfig);
            return appConfig;
        }

        string json = File.ReadAllText(ConfigPath);

        AppConfig config = SerializationHelper.FromJson<AppConfig>(json) ?? new AppConfig();
        Validate(config);

        return config;
    }

    public static void Save(AppConfig appConfig){
        Validate(appConfig);

        AppConfig = appConfig;

        Directory.CreateDirectory(ConfigDirectory);
        string json = SerializationHelper.ToJson(appConfig);
        File.WriteAllText(ConfigPath, json);
    }

    private static void Validate(AppConfig appConfig)
    {
        if (appConfig.HttpPort is < 1 or > 65535)
        {
            throw new ArgumentOutOfRangeException(
                nameof(appConfig.HttpPort),
                "HTTP port must be between 1 and 65535."
            );
        }

        if (appConfig.HttpTimeout <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(appConfig.HttpTimeout),
                "HTTP timeout must be greater than zero."
            );
        }
    }
}