using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using AtArayanKelebeklerTools.StorageHistory;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class GuildVaultInfoEventHandler : EventPacketHandler<GuildVaultInfoEvent>
{
    private readonly TrackingController _trackingController;

    public GuildVaultInfoEventHandler(TrackingController trackingController) : base((int) EventCodes.GuildVaultInfo)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(GuildVaultInfoEvent value)
    {
        if (_trackingController.IsTrackingAllowedByMainCharacter())
        {
            _trackingController.VaultController.SetOrAddCurrentGuildVault(new InternalVault(value.ObjectId,
                value.LocationGuidString, value.VaultGuidList, value.VaultNames, value.IconTags, true));
        }

        await Task.CompletedTask;
    }
}