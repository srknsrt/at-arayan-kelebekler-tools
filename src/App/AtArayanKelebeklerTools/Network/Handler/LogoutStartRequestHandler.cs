using AtArayanKelebeklerTools.Network.Manager;
using AtArayanKelebeklerTools.Network.Operations;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class LogoutStartRequestHandler(TrackingController trackingController) : RequestPacketHandler<LogoutStartRequest>((int) OperationCodes.LogoutStart)
{
    protected override Task OnActionAsync(LogoutStartRequest value)
    {
        trackingController.BeginLogoutDetection();
        return Task.CompletedTask;
    }
}