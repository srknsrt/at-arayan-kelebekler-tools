using System;
using System.Text.Json.Serialization;
using AtArayanKelebeklerTools.Common;

namespace AtArayanKelebeklerTools.EstimatedMarketValue;

public class EstQualityValueDto
{
    [JsonPropertyName("TS")]
    public long Ticks { get; set; }
    [JsonPropertyName("MV")]
    public long MarketValueInternal { get; set; }
    [JsonPropertyName("Q")]
    public ItemQuality Quality { get; set; }
}