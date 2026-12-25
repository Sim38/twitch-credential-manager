using System.Text.Json.Serialization;

public class AppConfig
{
    [JsonIgnore (Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ClientId {get; set;}
    public int HttpPort {get; set;} = 6967;
    public int HttpTimeout {get; set;} = 60;

    [JsonIgnore]
    public string EffectiveClientId => string.IsNullOrEmpty(ClientId) ? AppConstants.DefaultClientId : ClientId;
}