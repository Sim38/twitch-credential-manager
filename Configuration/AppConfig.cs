using System.Text.Json.Serialization;

public class AppConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
    public string ClientId {get; set;} = "lcdifqy2pf6zklxwl0hlxdk1cb90oa";
    public int HttpPort {get; set;} = 6967;
    public int HttpTimeout {get; set;} = 60;
}