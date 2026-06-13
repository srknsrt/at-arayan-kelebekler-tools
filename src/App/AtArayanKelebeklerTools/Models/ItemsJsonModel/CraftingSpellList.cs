using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class CraftingSpellList
{
    [JsonPropertyName("craftspell")]
    public object CraftSpell { get; set; }
}