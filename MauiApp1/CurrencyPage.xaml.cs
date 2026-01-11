using MauiApp1.Services;

namespace MauiApp1;

public partial class CurrencyPage : ContentPage
{
    private readonly CurrencyService _currencyService;

    public CurrencyPage()
    {
        InitializeComponent();
        _currencyService = new CurrencyService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRatesAsync();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadRatesAsync();
    }

    private async Task LoadRatesAsync()
    {
        LoadingSpinner.IsVisible = true;
        ratesList.IsVisible = false;

        var rates = await _currencyService.GetRatesAsync();
        
        ratesList.ItemsSource = rates;
        
        LoadingSpinner.IsVisible = false;
        ratesList.IsVisible = true;
    }
}
