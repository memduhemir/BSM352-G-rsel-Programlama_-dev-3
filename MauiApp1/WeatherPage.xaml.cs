using MauiApp1.Services;
using System.Collections.ObjectModel;

namespace MauiApp1;

public partial class WeatherPage : ContentPage
{
    private readonly WeatherService _weatherService;
    public ObservableCollection<CityWeatherItem> Cities { get; set; } = new();

    public WeatherPage()
    {
        InitializeComponent();
        _weatherService = new WeatherService();
        citiesList.ItemsSource = Cities;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCitiesAsync();
    }

    private async Task LoadCitiesAsync()
    {
        var savedCities = await _weatherService.GetCitiesAsync();
        Cities.Clear();
        foreach (var city in savedCities)
        {
            Cities.Add(city);
        }
    }

    private async void OnAddCityClicked(object sender, EventArgs e)
    {
        string cityName = CityEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(cityName))
        {
            await DisplayAlert("Hata", "Lütfen bir şehir adı giriniz.", "Tamam");
            return;
        }

        var newItem = _weatherService.CreateCityItem(cityName);
        
        // Şehir var uyarısı
        if (Cities.Any(c => c.NormalizedName == newItem.NormalizedName))
        {
            await DisplayAlert("Uyarı", "Bu şehir zaten listenizde var.", "Tamam");
            return;
        }

        Cities.Add(newItem);
        CityEntry.Text = string.Empty;

        // Hemen Kaydediliyor
        await _weatherService.SaveCitiesAsync(Cities.ToList());
    }

    private async void OnDeleteCityClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is CityWeatherItem itemToDelete)
        {
            Cities.Remove(itemToDelete);
            await _weatherService.SaveCitiesAsync(Cities.ToList());
        }
    }

    private void OnRefreshCityClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is CityWeatherItem item)
        {
            var index = Cities.IndexOf(item);
            if (index >= 0)
            {
                // URL'ye tarih eklenecek
                var baseUrl = item.ImageUrl.Split("&v=")[0];
                var newUrl = $"{baseUrl}&v={DateTime.Now.Ticks}";

                var newItem = new CityWeatherItem
                {
                    Name = item.Name,
                    NormalizedName = item.NormalizedName,
                    ImageUrl = newUrl
                };

                Cities[index] = newItem;
                // Kaydetme gerekli değil, ama kaydetme etkilemiyor.
            }
        }
    }

    private async void OnDeleteCityInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is CityWeatherItem itemToDelete)
        {
            Cities.Remove(itemToDelete);
            await _weatherService.SaveCitiesAsync(Cities.ToList());
        }
    }
}
