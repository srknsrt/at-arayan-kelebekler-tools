using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class OtherGrabbedLootEventHandler(TrackingController trackingController) : EventPacketHandler<GrabbedLootEvent>((int) EventCodes.OtherGrabbedLoot)
{
    protected override async Task OnActionAsync(GrabbedLootEvent value)
    {
        await trackingController.LootController.AddLootedItemAsync(value.Loot);
        await trackingController.LootController.AddLootAsync(value.Loot);
    }
}