using System;
using AtArayanKelebeklerTools.Common;

namespace AtArayanKelebeklerTools.EstimatedMarketValue;

public class EstQualityValue
{
    public DateTime Timestamp { get; set; }
    public FixPoint MarketValue { get; set; }
    public ItemQuality Quality { get; set; }
}