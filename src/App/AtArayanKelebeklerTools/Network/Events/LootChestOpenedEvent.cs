using AtArayanKelebeklerTools.Common;
using System;
using System.Collections.Generic;
using System.Reflection;
using AtArayanKelebeklerTools.Diagnostics;

namespace AtArayanKelebeklerTools.Network.Events;

public class LootChestOpenedEvent
{
    public LootChestOpenedEvent(Dictionary<byte, object> parameters)
    {
        try
        {
            if (parameters.TryGetValue(0, out object id))
            {
                Id = id.ObjectToInt();
            }
        }
        catch (Exception e)
        {
            DebugConsole.WriteError(MethodBase.GetCurrentMethod()?.DeclaringType, e);
        }
    }

    public int Id { get; set; }
}