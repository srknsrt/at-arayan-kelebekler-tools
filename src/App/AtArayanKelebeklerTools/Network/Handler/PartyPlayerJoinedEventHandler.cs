using AtArayanKelebeklerTools.Enumerations;
using AtArayanKelebeklerTools.Models.NetworkModel;
using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class PartyPlayerJoinedEventHandler : EventPacketHandler<PartyPlayerJoinedEvent>
{
    private readonly TrackingController _trackingController;

    public PartyPlayerJoinedEventHandler(TrackingController trackingController) : base((int) EventCodes.PartyPlayerJoined)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(PartyPlayerJoinedEvent value)
    {


        _trackingController?.EntityController?.AddEntity(new Entity
        {
            UserGuid = value.UserGuid,
            Name = value.Username,
            ObjectType = GameObjectType.Player,
            ObjectSubType = GameObjectSubType.Mob
        });

        await _trackingController?.EntityController?.AddToPartyAsync(value.UserGuid)!;
    }
}