using MauiApp1.Services;

namespace MauiApp1;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService;

    public LoginPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen e-posta ve şifre giriniz", "Tamam");
            return;
        }

        try
        {
            string token = await _authService.LoginAsync(EmailEntry.Text, PasswordEntry.Text);
            App.UserId = _authService.CurrentUserId;
            
            // Güvenli depolama kullanarak token'ı saklama

            await Shell.Current.GoToAsync("//MainPage");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }
}
