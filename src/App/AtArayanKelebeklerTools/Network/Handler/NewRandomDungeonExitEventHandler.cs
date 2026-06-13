using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System.Threading.Tasks;
using AtArayanKelebeklerTools.Cluster;

namespace AtArayanKelebeklerTools.Network.Handler;

public class NewRandomDungeonExitEventHandler(TrackingController trackingController) : EventPacketHandler<NewRandomDungeonExitEvent>((int) EventCodes.NewRandomDungeonExit)
{
    protected override Task OnActionAsync(NewRandomDungeonExitEvent value)
    {
        trackingController.DungeonController.AddRandomDungeonExit(value.ToRandomDungeonExitInfo(ClusterController.CurrentCluster.Index));
        return Task.CompletedTask;
    }
}