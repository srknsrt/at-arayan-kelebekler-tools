using AtArayanKelebeklerTools.Common;
using AtArayanKelebeklerTools.Localization;
using AtArayanKelebeklerTools.Network.Manager;
using AtArayanKelebeklerTools.ViewModels;
using AtArayanKelebeklerTools.Views;
using System.Windows;

namespace AtArayanKelebeklerTools.UserControls;

/// <summary>
/// Interaction logic for StorageHistoryControl.xaml
/// </summary>
public partial class StorageHistoryControl
{
    public StorageHistoryControl()
    {
        InitializeComponent();
    }

    private void ButtonDeleteCurrentStorage_OnClick(object sender, RoutedEventArgs e)
    {
        var dialog = new DialogWindow(LocalizationController.Translation("DELETE_SELECTED_STORAGE"), LocalizationController.Translation("SURE_YOU_WANT_TO_DELETE_SELECTED_STORAGE"));
        var dialogResult = dialog.ShowDialog();

        var vm = (MainWindowViewModel)DataContext;

        if (dialogResult is true)
        {
            var trackingController = ServiceLocator.Resolve<TrackingController>();
            trackingController?.VaultController?.RemoveVault(vm.VaultBindings?.VaultSelected);
        }
    }
}