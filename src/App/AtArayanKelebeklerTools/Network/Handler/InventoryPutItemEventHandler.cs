using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class InventoryPutItemEventHandler : EventPacketHandler<InventoryPutItemEvent>
{
    private readonly TrackingController _trackingController;

    public InventoryPutItemEventHandler(TrackingController trackingController) : base((int) EventCodes.InventoryPutItem)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(InventoryPutItemEvent value)
    {
        await Task.CompletedTask;
    }
}