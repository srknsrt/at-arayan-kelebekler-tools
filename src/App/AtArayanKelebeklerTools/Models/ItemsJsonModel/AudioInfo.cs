using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class AudioInfo
{
    [JsonPropertyName("@name")]
    public string Name { get; set; }
}