using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.GameFileData.Models;

public class MobJsonRootObject
{
    [JsonPropertyName("Mobs")]
    public MobObjects Mobs { get; set; }
}