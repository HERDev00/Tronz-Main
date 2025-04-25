using Microsoft.Maui.Controls.PlatformConfiguration;

using Tronzelas.Client.View.StartingPage;
using Tronzelas.Client.View.Home;
using Tronzelas.Client.View.Paymant;
using Tronzelas.Client.View.AnaliseLote;
using Tronzelas.Client.View.PoliticasPrivac;
using Tronzelas.Client.ViewModel.Politicas;
using Tronzelas.Client.View.Termos;
using Tronzelas.Client.View.EditarPerfil;
using Tronzelas.Client.View.Perfil;

namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		OnStart();
		MainPage = new AppShell();
		
	}
	/*protected async override  void OnStart()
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
	}*/
}
