using AtArayanKelebeklerTools.Network.Manager;
using AtArayanKelebeklerTools.Network.Operations;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class LogoutCancelRequestHandler(TrackingController trackingController) : RequestPacketHandler<LogoutCancelRequest>((int) OperationCodes.LogoutCancel)
{
    protected override Task OnActionAsync(LogoutCancelRequest value)
    {
        trackingController.CancelLogoutDetection();
        return Task.CompletedTask;
    }
}