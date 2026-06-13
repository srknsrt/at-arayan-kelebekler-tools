using AtArayanKelebeklerTools.Network.Manager;
using AtArayanKelebeklerTools.Network.Operations.Responses;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class UseShrineRequestHandler : RequestPacketHandler<UseShrineRequest>
{
    private readonly TrackingController _trackingController;

    public UseShrineRequestHandler(TrackingController trackingController) : base((int) OperationCodes.UseShrine)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(UseShrineRequest value)
    {
        await Task.CompletedTask;
    }
}