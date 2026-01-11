using System.Xml.Linq;

namespace MauiApp1.Services;

public class NewsService
{
    private readonly HttpClient _httpClient;

    public NewsService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<NewsItem>> GetNewsAsync(string categoryUrl)
    {
        try
        {
            var response = await _httpClient.GetStringAsync(categoryUrl);
            var doc = XDocument.Parse(response);

            var items = doc.Descendants("item").Select(item => new NewsItem
            {
                Title = item.Element("title")?.Value ?? "",
                Link = item.Element("link")?.Value ?? "",
                Description = item.Element("description")?.Value ?? "",
                PubDate = item.Element("pubDate")?.Value ?? "",
                ImageUrl = item.Descendants().FirstOrDefault(e => e.Name.LocalName == "content" && e.Attribute("url") != null)?.Attribute("url")?.Value 
                           ?? item.Element("enclosure")?.Attribute("url")?.Value 
                           ?? "dotnet_bot.png" // Fallback image
            }).ToList();

            return items;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching news: {ex.Message}");
            return new List<NewsItem>();
        }
    }
}

public class NewsItem
{
    public string Title { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PubDate { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
