using AtArayanKelebeklerTools.Network.Manager;
using AtArayanKelebeklerTools.Network.Operations.Responses;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class ActionOnBuildingStartRequestHandler : RequestPacketHandler<ActionOnBuildingStartRequest>
{
    private readonly TrackingController _trackingController;

    public ActionOnBuildingStartRequestHandler(TrackingController trackingController) : base((int) OperationCodes.ActionOnBuildingStart)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(ActionOnBuildingStartRequest value)
    {
        _trackingController.SetUpcomingRepair(value.BuildingObjectId, value.Costs);
        _trackingController.TradeController.SetUpcomingTrade(value.BuildingObjectId, value.Ticks, value.Costs, value.Quantity, value.ItemIndex);
        await Task.CompletedTask;
    }
}