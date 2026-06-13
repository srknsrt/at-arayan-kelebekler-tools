using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class LeaveEventHandler(TrackingController trackingController) : EventPacketHandler<LeaveEvent>((int) EventCodes.Leave)
{
    protected override Task OnActionAsync(LeaveEvent value)
    {
        if (value.ObjectId is { } objectId)
        {
            trackingController.CombatController.CombatEventTracker.RemoveKnownMob(objectId);
        }

        return Task.CompletedTask;
    }
}