using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Dungeon.Models;

public class MistsMaps
{
    [JsonPropertyName("mapset")]
    public List<MapSet> MapSet { get; set; }
}