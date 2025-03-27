using Microsoft.Maui.Controls.PlatformConfiguration;

using Tronzelas.Client.View.StartingPage;
using Tronzelas.Client.View.Home;

namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		MainPage = new AppShell();
		OnStart();
	}

	protected override async void OnStart()
	{
		string? emailUsuario = await SecureStorage.Default.GetAsync("emailUsuario");
		if (emailUsuario != null)
		{
			await Shell.Current.GoToAsync($"//{nameof(HomeView)}");
		}
		else
		{
			await Shell.Current.GoToAsync($"///{nameof(StartingPageView)}");
		}
	}
}
