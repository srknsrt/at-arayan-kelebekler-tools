using AtArayanKelebeklerTools.Common;
using AtArayanKelebeklerTools.Models;
using System;
using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Dungeon.Models;

public class Loot
{
    public string UniqueName { get; set; }
    public DateTime UtcDiscoveryTime { get; set; }
    public int Quantity { get; set; }
    public long EstimatedMarketValueInternal { get; set; }
    [JsonIgnore]
    public Item Item => ItemController.GetItemByUniqueName(UniqueName);
    [JsonIgnore]
    public FixPoint EstimatedMarketValue => FixPoint.FromInternalValue(EstimatedMarketValueInternal);
    [JsonIgnore]
    public string Hash => $"{UniqueName}{UtcDiscoveryTime.Ticks}{Quantity}{EstimatedMarketValueInternal}";
}