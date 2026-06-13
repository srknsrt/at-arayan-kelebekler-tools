using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class PartyJoinedEventHandler(TrackingController trackingController) : EventPacketHandler<PartyJoinedEvent>((int) EventCodes.PartyJoined)
{
    protected override async Task OnActionAsync(PartyJoinedEvent value)
    {
        await trackingController.EntityController.SetPartyAsync(value.PartyUsers);
    }
}