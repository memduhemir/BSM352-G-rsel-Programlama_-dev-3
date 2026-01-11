namespace MauiApp1;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

        Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
        Routing.RegisterRoute(nameof(TodoDetailPage), typeof(TodoDetailPage));
        Routing.RegisterRoute(nameof(NewsDetailPage), typeof(NewsDetailPage));
    }
}
