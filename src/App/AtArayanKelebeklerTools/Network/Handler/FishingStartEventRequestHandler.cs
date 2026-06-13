using AtArayanKelebeklerTools.Network.Manager;
using AtArayanKelebeklerTools.Network.Operations;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class FishingStartEventRequestHandler : RequestPacketHandler<FishingStartRequest>
{
    private readonly TrackingController _trackingController;

    public FishingStartEventRequestHandler(TrackingController trackingController) : base((int) OperationCodes.FishingStart)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(FishingStartRequest value)
    {
        _trackingController.GatheringController.FishingIsStarted(value.EventId, value.ItemIndex);
        await Task.CompletedTask;
    }
}