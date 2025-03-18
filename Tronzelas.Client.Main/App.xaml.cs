using Microsoft.Maui.Controls.PlatformConfiguration;
using Tronzelas.Client.View.Leiloes;

using Tronzelas.Client.View.CriarConta;
using Tronzelas.Client.View.Leiloes;
using Tronzelas.Client.View.LogarConta;
using Tronzelas.Client.View.StartingPage;
using Tronzelas.Client.ViewModel;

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
		string emailUsuario = await SecureStorage.Default.GetAsync("emailUsuario");
		if (emailUsuario != null)
		{
			await Shell.Current.GoToAsync($"//{nameof(LeiloesView)}");
		}
		else
		{
			await Shell.Current.GoToAsync($"//{nameof(StartingPageView)}");
		}
	}
}
