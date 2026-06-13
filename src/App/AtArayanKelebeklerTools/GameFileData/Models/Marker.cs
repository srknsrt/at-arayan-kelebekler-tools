using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.GameFileData.Models;

public class Marker
{
    [JsonPropertyName("@type")]
    public string Type { get; set; }
}