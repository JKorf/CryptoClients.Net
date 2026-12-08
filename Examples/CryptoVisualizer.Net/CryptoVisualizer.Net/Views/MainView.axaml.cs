using Avalonia.Controls;

namespace CryptoVisualizer.Net.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        ChartMenu.SelectedIndex = 0;
        ChartMenu.SelectionChanged += OnChartSelectionChanged;
    }

    private void OnChartSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var showCandlesticks = ChartMenu.SelectedItem == CandlesticksTab;
        var showTreemap = ChartMenu.SelectedItem == TreemapTab;
        if (showCandlesticks)
            CandlestickHost.Content ??= new CandlestickView();
        if (showTreemap)
            TreemapHost.Content ??= new TreemapView();

        LiveTradesView.IsVisible = !showCandlesticks && !showTreemap;
        CandlestickHost.IsVisible = showCandlesticks;
        TreemapHost.IsVisible = showTreemap;
    }
}
