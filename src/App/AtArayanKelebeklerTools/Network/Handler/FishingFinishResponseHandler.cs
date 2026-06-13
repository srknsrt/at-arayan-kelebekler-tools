using AtArayanKelebeklerTools.Network.Manager;
using AtArayanKelebeklerTools.Network.Operations;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class FishingFinishResponseHandler : ResponsePacketHandler<FishingFinishResponse>
{
    private readonly TrackingController _trackingController;

    public FishingFinishResponseHandler(TrackingController trackingController) : base((int) OperationCodes.FishingFinish)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(FishingFinishResponse value)
    {
        _trackingController.GatheringController.CloseFishingEvent();
        await Task.CompletedTask;
    }
}