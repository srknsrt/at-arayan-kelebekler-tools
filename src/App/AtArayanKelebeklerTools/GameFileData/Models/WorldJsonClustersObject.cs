using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.GameFileData.Models;

public class WorldJsonClustersObject
{
    [JsonPropertyName("clusters")]
    public WorldJsonClusterObject Clusters { get; set; }
}