using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class CanHarvest
{
    [JsonPropertyName("@resourcetype")]
    public string ResourceType { get; set; }
}