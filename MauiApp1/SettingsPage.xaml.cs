namespace MauiApp1;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
        LoadThemePreference();
	}

    private void LoadThemePreference()
    {
        // Varsayılan olarak Light
        var currentTheme = Application.Current.UserAppTheme;
        
        // Eğer sistem varsayılanı, karanlık tema ise karanlık modu aktif et
        ThemeSwitch.IsToggled = currentTheme == AppTheme.Dark;
    }

    private void OnThemeSwitchToggled(object sender, ToggledEventArgs e)
    {
        var newTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
        Application.Current.UserAppTheme = newTheme;

        // Kullanıcı tercihi kalıcı tutma 
    }
}
