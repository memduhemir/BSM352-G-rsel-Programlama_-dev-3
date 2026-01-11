using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MauiApp1.Services;

public class CurrencyService
{
    private readonly HttpClient _httpClient;

    public CurrencyService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<CurrencyRate>> GetRatesAsync()
    {
        try
        {
            var response = await _httpClient.GetStringAsync("https://finans.truncgil.com/today.json");
            
            // API'den gelen veri bir dictionary'dir. Anahtarlar para birimleri, değerler ise para birimlerinin detaylarıdır.
            // "Update_Date" de bir anahtar, bu anahtarı filtrelememiz veya işlememiz gerekir.
            var rawData = JsonSerializer.Deserialize<Dictionary<string, object>>(response);
            
            var rates = new List<CurrencyRate>();

            if (rawData != null)
            {
                foreach (var item in rawData)
                {
                    if (item.Key == "Update_Date") continue;

                    // JsonElement değerini al 
                    if (item.Value is JsonElement element)
                    {
                        var rate = new CurrencyRate
                        {
                            Name = item.Key,
                            Buying = element.GetProperty("Alış").GetString(),
                            Selling = element.GetProperty("Satış").GetString(),
                            Type = element.GetProperty("Tür").GetString(),
                            Change = element.GetProperty("Değişim").GetString()
                        };
                        rates.Add(rate);
                    }
                }
            }

            return rates;
        }
        catch (Exception ex)
        {
            // Bir hata oluşursa hata mesajını ekrana yazdır
            Console.WriteLine($"Error fetching rates: {ex.Message}");
            return new List<CurrencyRate>();
        }
    }
}

public class CurrencyRate
{
    public string Name { get; set; } = string.Empty;
    public string Buying { get; set; } = string.Empty;
    public string Selling { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Change { get; set; } = string.Empty;
}
