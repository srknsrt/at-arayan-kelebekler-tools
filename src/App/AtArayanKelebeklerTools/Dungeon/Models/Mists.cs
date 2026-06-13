using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Dungeon.Models;

public class Mists
{
    [JsonPropertyName("mistsmaps")]
    public MistsMaps MistsMaps { get; set; }
}