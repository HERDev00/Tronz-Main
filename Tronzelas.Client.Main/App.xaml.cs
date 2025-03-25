using Microsoft.Maui.Controls.PlatformConfiguration;
using Tronzelas.Client.View.Leiloes;
using Tronzelas.Client.View.StartingPage;

namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		string? emailUsuario = SecureStorage.Default.GetAsync("emailUsuario").Result;
		if (!string.IsNullOrEmpty(emailUsuario))
		{
			return new Window(MainPage = new AppShell());
		}
		else
		{
			return new Window(MainPage = new StartShell());
		}
	}
}
