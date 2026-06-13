using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public sealed class PlayerTradeUpdateEventHandler(TrackingController trackingController) : EventPacketHandler<PlayerTradeUpdateEvent>((int) EventCodes.PlayerTradeUpdate)
{
    protected override async Task OnActionAsync(PlayerTradeUpdateEvent value)
    {
        trackingController.TradeController.UpdatePlayerTrade(value.Update);
        await Task.CompletedTask;
    }
}