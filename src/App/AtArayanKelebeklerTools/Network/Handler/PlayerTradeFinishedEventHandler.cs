using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public sealed class PlayerTradeFinishedEventHandler(TrackingController trackingController) : EventPacketHandler<PlayerTradeFinishedEvent>((int) EventCodes.PlayerTradeFinished)
{
    protected override async Task OnActionAsync(PlayerTradeFinishedEvent value)
    {
        await trackingController.TradeController.PlayerTradeFinishedAsync(value.TradeId);
    }
}