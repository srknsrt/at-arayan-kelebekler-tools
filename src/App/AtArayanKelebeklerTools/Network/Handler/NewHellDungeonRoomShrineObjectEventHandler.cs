using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class NewHellDungeonRoomShrineObjectEventHandler(TrackingController trackingController) : EventPacketHandler<NewHellDungeonRoomShrineObjectEvent>((int) EventCodes.NewHellDungeonRoomShrineObject)
{
    protected override async Task OnActionAsync(NewHellDungeonRoomShrineObjectEvent value)
    {


        await trackingController.DungeonController?.SetDungeonEventInformationAsync(value.Id, value.ObjectName)!;
        await Task.CompletedTask;
    }
}