using AtArayanKelebeklerTools.GameFileData.Converter;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.GameFileData.Models;

public class MiniMapMarkers
{
    [JsonPropertyName("marker")]
    [JsonConverter(typeof(MarkerToMarkersListConverter))]
    public List<Marker> Marker { get; set; }
}