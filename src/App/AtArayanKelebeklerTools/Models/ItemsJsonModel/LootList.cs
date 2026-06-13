using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class LootList
{
    [JsonPropertyName("loot")]
    public object Loot { get; set; }
}