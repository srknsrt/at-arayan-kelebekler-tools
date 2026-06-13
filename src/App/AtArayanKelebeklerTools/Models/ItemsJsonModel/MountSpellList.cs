using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class MountSpellList
{
    [JsonPropertyName("mountspell")]
    public object MountSpell { get; set; }
}