using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1;

public partial class App : Application
{
    public static string UserId { get; set; }

	public App()
	{
		InitializeComponent();

        Application.Current.RequestedThemeChanged += (s, a) => UpdateTheme(a.RequestedTheme);
        UpdateTheme(Application.Current.RequestedTheme);
	}

    private void UpdateTheme(AppTheme theme)
    {
        var resources = Application.Current.Resources;

        if (theme == AppTheme.Dark)
        {
            resources["PageBackgroundColor"] = Color.FromArgb("#121212");
            resources["CardBackgroundColor"] = Color.FromArgb("#1E1E1E");
            resources["PrimaryTextColor"] = Color.FromArgb("#E0E0E0");
            resources["SecondaryTextColor"] = Color.FromArgb("#B0B0B0");
            resources["SeparatorColor"] = Color.FromArgb("#333333");
            resources["InputBackgroundColor"] = Color.FromArgb("#2C2C2C");
        }
        else
        {
            resources["PageBackgroundColor"] = Colors.White;
            resources["CardBackgroundColor"] = Colors.White;
            resources["PrimaryTextColor"] = Colors.Black;
            resources["SecondaryTextColor"] = Color.FromArgb("#666666");
            resources["SeparatorColor"] = Color.FromArgb("#E0E0E0");
            resources["InputBackgroundColor"] = Colors.White;
        }
    }

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}

}
