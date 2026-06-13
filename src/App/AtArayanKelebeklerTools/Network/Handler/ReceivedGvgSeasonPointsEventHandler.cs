using AtArayanKelebeklerTools.Enumerations;
using AtArayanKelebeklerTools.EventLogging;
using AtArayanKelebeklerTools.EventLogging.Notification;
using AtArayanKelebeklerTools.Localization;
using AtArayanKelebeklerTools.Network.Events;
using AtArayanKelebeklerTools.Network.Manager;
using System;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Handler;

public class ReceivedGvgSeasonPointsEventHandler : EventPacketHandler<ReceivedGvgSeasonPointsEvent>
{
    private readonly TrackingController _trackingController;

    public ReceivedGvgSeasonPointsEventHandler(TrackingController trackingController) : base((int) EventCodes.ReceivedGvgSeasonPoints)
    {
        _trackingController = trackingController;
    }

    protected override async Task OnActionAsync(ReceivedGvgSeasonPointsEvent value)
    {
        await Task.CompletedTask;
    }

    private TrackingNotification SetSeasonPointsNotification(int seasonPoints)
    {
        return new TrackingNotification(DateTime.Now, new SeasonPointsNotificationFragment(LocalizationController.Translation("YOU_HAVE"), AttributeStatOperator.Plus, seasonPoints,
            LocalizationController.Translation("SEASON_POINTS"), LocalizationController.Translation("GAINED")), LoggingFilterType.SeasonPoints);
    }
}