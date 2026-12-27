using System.Text.Json.Serialization;

public class AppConfig
{
    [JsonIgnore (Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ClientId {get; set;}
    public int HttpPort {get; set;} = AppConstants.DefaultHttpPort;
    public int HttpTimeout {get; set;} = AppConstants.DefaultHttpTimeout;
    public string[] Scopes {get; set;} = AppConstants.DefaultScopes;

    [JsonIgnore]
    public string EffectiveClientId => string.IsNullOrEmpty(ClientId) ? AppConstants.DefaultClientId : ClientId;

    public AppConfig() { }
    public AppConfig(AppConfig appConfig)
    {
        ClientId = appConfig.ClientId;
        HttpPort = appConfig.HttpPort;
        HttpTimeout = appConfig.HttpTimeout;
        Scopes = appConfig.Scopes.ToArray();
    }
}