using System.Text.Json;

namespace MauiApp1.Services;

public class WeatherService
{
    private const string STORAGE_FILE = "cities.json";
    private readonly string _filePath;

    public WeatherService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, STORAGE_FILE);
    }

    public async Task<List<CityWeatherItem>> GetCitiesAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new List<CityWeatherItem>();
        }

        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            var cities = JsonSerializer.Deserialize<List<CityWeatherItem>>(json);
            return cities ?? new List<CityWeatherItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading cities: {ex.Message}");
            return new List<CityWeatherItem>();
        }
    }

    public async Task SaveCitiesAsync(List<CityWeatherItem> cities)
    {
        try
        {
            var json = JsonSerializer.Serialize(cities);
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving cities: {ex.Message}");
        }
    }

    public CityWeatherItem CreateCityItem(string cityName)
    {
        string normalizedName = NormalizeCityName(cityName);
        // Hava durumu için gerekli bilgileri URL'den alıyoruz
        string imageUrl = $"https://www.mgm.gov.tr/sunum/tahmin-show-2.aspx?m={normalizedName}&basla=1&bitir=5&rC=111&rZ=fff";
        
        return new CityWeatherItem
        {
            Name = cityName.ToUpper(), // Görüntüdeki isim
            ImageUrl = imageUrl,
            NormalizedName = normalizedName
        };
    }

    private string NormalizeCityName(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        return input.ToUpper()
            .Replace("Ç", "C")
            .Replace("Ö", "O")
            .Replace("Ş", "S")
            .Replace("İ", "I")
            .Replace("I", "I")
            .Replace("Ü", "U")
            .Replace("Ğ", "G");
    }
}

public class CityWeatherItem
{
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
}
