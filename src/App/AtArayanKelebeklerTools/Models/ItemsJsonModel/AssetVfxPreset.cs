using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class AssetVfxPreset
{
    [JsonPropertyName("@name")]
    public string Name { get; set; }
}