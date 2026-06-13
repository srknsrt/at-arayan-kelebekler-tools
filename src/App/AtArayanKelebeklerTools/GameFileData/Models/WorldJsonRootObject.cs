using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.GameFileData.Models;

public class WorldJsonRootObject
{
    [JsonPropertyName("world")]
    public WorldJsonClustersObject World { get; set; }
}