using Microsoft.Maui.Controls.PlatformConfiguration;
using Tronzelas.Client.View.Home;


namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		OnStart();
		
		
	}
	protected async override  void OnStart()
	{
		string? emailUsuario = await SecureStorage.Default.GetAsync("emailUsuario");
		MainPage = new AppShell();
		if (emailUsuario != null)
		{
		 	Load();
		}
	}
	private void Load()
	{
	 Shell.Current.GoToAsync($"//{nameof(HomeView)}", animate: false);
	}
}
