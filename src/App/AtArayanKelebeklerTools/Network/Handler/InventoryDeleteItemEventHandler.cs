using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class InventoryDeleteItemEventHandler : EventPacketHandler<InventoryDeleteItemEvent>
{
    private readonly TrackingController _trackingController;

    public InventoryDeleteItemEventHandler(TrackingController trackingController) : base((int) EventCodes.InventoryDeleteItem)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(InventoryDeleteItemEvent value)
    {
        await Task.CompletedTask;
    }
}