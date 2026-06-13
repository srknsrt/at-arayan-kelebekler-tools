using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace AtArayanKelebeklerTools.AvalonMapper;

public partial class AvalonMapperControl : UserControl
{
    private List<AvalonMap> _allMaps = new();
    private readonly string _dataDir;

    public AvalonMapperControl()
    {
        InitializeComponent();
        _dataDir = Path.Combine(AppContext.BaseDirectory, "AvalonMapper", "Data");
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var jsonPath = Path.Combine(_dataDir, "avalon_maps.json");
        if (!File.Exists(jsonPath)) return;
        var json = File.ReadAllText(jsonPath);
        _allMaps = JsonSerializer.Deserialize<List<AvalonMap>>(json) ?? new();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        if (SearchBox == null || MapList == null) return;

        var search = SearchBox.Text?.Trim().ToLowerInvariant() ?? "";

        var filtered = _allMaps
            .Where(m => string.IsNullOrEmpty(search) || m.Name.ToLowerInvariant().Contains(search))
            .OrderBy(m => m.Tier)
            .ThenBy(m => m.Name)
            .ToList();

        MapList.ItemsSource = filtered;
        ResultCount.Text = $"{filtered.Count} harita bulundu";
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void MapCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border b && b.Tag is AvalonMap map)
            ShowMap(map);
    }

    private void ShowMap(AvalonMap map)
    {
        var imgPath = Path.Combine(_dataDir, "maps", map.Image);
        if (File.Exists(imgPath))
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.UriSource = new Uri(imgPath, UriKind.Absolute);
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();
            MapImage.Source = bmp;
        }
        else
        {
            MapImage.Source = null;
        }

        MapNameText.Text = $"[T{map.Tier}] {map.Name}";
        ResourcesDetailText.Text = string.IsNullOrEmpty(map.Resources) ? "" : $"Kaynaklar: {map.Resources}";

        GoldDetailText.Text  = map.GoldCount.ToString();
        BlueDetailText.Text  = map.BlueCount.ToString();
        GreenDetailText.Text = map.GreenCount.ToString();

        GoldBadgeDetail.Visibility  = map.GoldCount  > 0 ? Visibility.Visible : Visibility.Collapsed;
        BlueBadgeDetail.Visibility  = map.BlueCount  > 0 ? Visibility.Visible : Visibility.Collapsed;
        GreenBadgeDetail.Visibility = map.GreenCount > 0 ? Visibility.Visible : Visibility.Collapsed;

        NoSelectionText.Visibility = Visibility.Collapsed;
        MapDetailPanel.Visibility  = Visibility.Visible;
    }
}
