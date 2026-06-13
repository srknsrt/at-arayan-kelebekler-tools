using AtArayanKelebeklerTools.Enumerations;
using System;

namespace AtArayanKelebeklerTools.Models.NetworkModel;

public class ValuePerHour
{
    public DateTime DateTime { get; set; }
    public CityFaction CityFaction { get; set; } = CityFaction.Unknown;
    public double Value { get; set; }
}