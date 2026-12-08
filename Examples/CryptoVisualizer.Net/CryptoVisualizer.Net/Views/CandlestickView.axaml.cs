using Avalonia.Controls;
using Avalonia.Interactivity;
using CryptoClients.Net.Interfaces;
using CryptoVisualizer.Net.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CryptoVisualizer.Net.Views;

public partial class CandlestickView : UserControl
{
    private readonly CandlestickViewModel _viewModel;

    public CandlestickView()
    {
        _viewModel = new CandlestickViewModel(App.Current.Services.GetRequiredService<IExchangeSharedApiClient>());
        InitializeComponent();
        DataContext = _viewModel;
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _viewModel.Activate();
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        _viewModel.Deactivate();
        base.OnUnloaded(e);
    }
}
