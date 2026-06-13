using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class SocketPreset
{
    [JsonPropertyName("@name")]
    public string Name { get; set; }
}