using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class UpgradeResource
{
    [JsonPropertyName("@uniquename")]
    public string UniqueName { get; set; }

    [JsonPropertyName("@count")]
    public string Count { get; set; }
}