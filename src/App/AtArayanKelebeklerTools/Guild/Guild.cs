using System.Collections.Generic;

namespace AtArayanKelebeklerTools.Guild;

public class Guild
{
    public string GuildId { get; set; }
    public List<SiphonedEnergyItem> SiphonedEnergies { get; set; } = new ();
}