using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Dungeon.Models;

public class MistsJsonRootObject
{
    [JsonPropertyName("mists")]
    public Mists Mists { get; set; }
}