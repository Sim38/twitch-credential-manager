using System.Text.Json;
using Microsoft.AspNetCore.Components;

public static class SerializationHelper
{

    private static JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public static T? FromJson<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json, jsonSerializerOptions);
    }

    public static string ToJson<T>(T value)
    {
        return JsonSerializer.Serialize(value, jsonSerializerOptions);
    }
}