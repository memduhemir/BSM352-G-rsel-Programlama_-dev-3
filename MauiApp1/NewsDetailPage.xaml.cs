namespace MauiApp1;

[QueryProperty(nameof(Url), "url")]
[QueryProperty(nameof(NewsTitle), "title")]
public partial class NewsDetailPage : ContentPage
{
    private string _url;
    public string Url
    {
        get => _url;
        set
        {
            _url = Uri.UnescapeDataString(value);
            LoadUrl();
        }
    }

    // Paylaşım için haber başlığını tutuyoruz
    public string NewsTitle { get; set; }

    public NewsDetailPage()
    {
        InitializeComponent();
        NewsWebView.Navigated += NewsWebView_Navigated;
    }

    private void LoadUrl()
    {
        if (!string.IsNullOrEmpty(_url))
        {
            NewsWebView.Source = _url;
        }
    }

    private void NewsWebView_Navigated(object sender, WebNavigatedEventArgs e)
    {
        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;
    }

    private async void OnShareClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(Url)) return;

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Uri = Url,
            Title = NewsTitle ?? "Haber Paylaşımı"
        });
    }
}
