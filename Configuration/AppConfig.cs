using System.Text.Json.Serialization;

public class AppConfig
{
    [JsonIgnore (Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ClientId {get; set;}
    public int HttpPort {get; set;} = AppConstants.DefaultHttpPort;
    public int HttpTimeout {get; set;} = AppConstants.DefaultHttpTimeout;

    [JsonIgnore]
    public string EffectiveClientId => string.IsNullOrEmpty(ClientId) ? AppConstants.DefaultClientId : ClientId;
}