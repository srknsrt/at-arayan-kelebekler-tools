using System;
using System.Collections.Generic;

namespace AtArayanKelebeklerTools.EstimatedMarketValue;

public class EstimatedMarketValueObject
{
    public string UniqueItemName { get; set; }
    public List<EstQualityValue> EstimatedMarketValues { get; set; }
}