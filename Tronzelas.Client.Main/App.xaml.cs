using Microsoft.Maui.Controls.PlatformConfiguration;

using Tronzelas.Client.View.StartingPage;
using Tronzelas.Client.View.Home;

namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		OnStart();
		MainPage = new AppShell();
		
		
	}
	protected async override  void OnStart()
	{
		string? emailUsuario = await SecureStorage.Default.GetAsync("emailUsuario");
		
		if (emailUsuario != null)
		{
		 	Load();
		}
	}
	private void Load()
	{
		Shell.Current.GoToAsync($"//{nameof(HomeView)}");
		
	}
}
