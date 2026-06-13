using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class PartyDisbandedEventHandler : EventPacketHandler<PartyDisbandedEvent>
{
    private readonly TrackingController _trackingController;

    public PartyDisbandedEventHandler(TrackingController trackingController) : base((int) EventCodes.PartyDisbanded)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(PartyDisbandedEvent value)
    {
        await _trackingController.EntityController.ResetPartyMemberAsync();
        await _trackingController.EntityController.AddLocalEntityToPartyAsync();
    }
}