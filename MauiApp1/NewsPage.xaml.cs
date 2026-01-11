using MauiApp1.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MauiApp1;

public partial class NewsPage : ContentPage
{
    private readonly NewsService _newsService;
    public ObservableCollection<CategoryItem> Categories { get; set; } = new();
    
    // Seçilen kategoriyi UI durumunu güncelleme için depolama
    private CategoryItem _selectedCategory;

    public NewsPage()
    {
        InitializeComponent();
        _newsService = new NewsService();
        BindingContext = this;

        InitializeCategories();
    }

    private void InitializeCategories()
    {
        Categories.Add(new CategoryItem { Name = "Manşet", Url = "https://www.trthaber.com/manset_articles.rss", IsSelected = true });
        Categories.Add(new CategoryItem { Name = "Son Dakika", Url = "https://www.trthaber.com/sondakika_articles.rss" });
        Categories.Add(new CategoryItem { Name = "Gündem", Url = "https://www.trthaber.com/gundem_articles.rss" });
        Categories.Add(new CategoryItem { Name = "Ekonomi", Url = "https://www.trthaber.com/ekonomi_articles.rss" });
        Categories.Add(new CategoryItem { Name = "Spor", Url = "https://www.trthaber.com/spor_articles.rss" });
        Categories.Add(new CategoryItem { Name = "Bilim Teknoloji", Url = "https://www.trthaber.com/bilim_teknoloji_articles.rss" });
        Categories.Add(new CategoryItem { Name = "Güncel", Url = "https://www.trthaber.com/guncel_articles.rss" });

        categoriesList.ItemsSource = Categories;
        
        // İlk kategoriyi varsayılan olarak seç
        _selectedCategory = Categories.First();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Eğer liste boş ise kategorileri yükle
        if (newsList.ItemsSource == null)
        {
            await LoadNewsAsync(_selectedCategory.Url);
        }
    }

    private async void OnCategorySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CategoryItem selected)
        {
            // Kategori seçildiğinde haberleri yeniden yükleme
            _selectedCategory.IsSelected = false;
            selected.IsSelected = true;
            _selectedCategory = selected;

            await LoadNewsAsync(selected.Url);
            
            // Seçimi temizleme
            categoriesList.SelectedItem = null; 
        }
    }

    private async Task LoadNewsAsync(string url)
    {
        LoadingSpinner.IsVisible = true;
        newsList.IsVisible = false;

        var news = await _newsService.GetNewsAsync(url);
        newsList.ItemsSource = news;

        LoadingSpinner.IsVisible = false;
        newsList.IsVisible = true;
    }

    private async void OnNewsTapped(object sender, EventArgs e)
    {
        if (sender is View view && view.GestureRecognizers.FirstOrDefault() is TapGestureRecognizer tap && tap.CommandParameter is string link)
        {
            try
            {
                // Haber başlığını bulma
                string title = "Haber";
                if (view.BindingContext is NewsItem item)
                {
                    title = item.Title;
                }

                await Shell.Current.GoToAsync($"{nameof(NewsDetailPage)}?url={Uri.EscapeDataString(link)}&title={Uri.EscapeDataString(title)}");
            }
            catch (Exception ex)
            {
                 await DisplayAlert("Hata", "Haber detayı açılamadı", "Tamam");
            }
        }
    }
}

public class CategoryItem : System.ComponentModel.INotifyPropertyChanged
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    private bool _isSelected;
    public bool IsSelected 
    { 
        get => _isSelected;
        set 
        {
            _isSelected = value;
            OnPropertyChanged(nameof(IsSelected));
            OnPropertyChanged(nameof(BackgroundColor));
            OnPropertyChanged(nameof(TextColor));
        }
    }

    public Color BackgroundColor => IsSelected ? Color.FromArgb("#4e54c8") : Colors.White;
    public Color TextColor => IsSelected ? Colors.White : Color.FromArgb("#333");

    public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
}
