using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class FootStepVfxPreset
{
    [JsonPropertyName("@name")]
    public string Name { get; set; }
}