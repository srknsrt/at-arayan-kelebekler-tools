using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class ItemsJson
{
    [JsonPropertyName("items")]
    public Items Items { get; set; }
}