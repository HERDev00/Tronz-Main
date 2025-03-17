using Microsoft.Maui.Controls.PlatformConfiguration;
using Tronzelas.Client.View.Leiloes;

using Tronzelas.Client.View.CriarConta;
using Tronzelas.Client.View.Leiloes;
using Tronzelas.Client.View.LogarConta;

using Tronzelas.Client.ViewModel;

namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

	}

	protected override async Task<Window> CreateWindowAsync(IActivationState? activationState)
	{
	
		string emailusuario = await SecureStorage.Default.GetAsync("email");
		if(string.IsNullOrEmpty(emailusuario)) return new Window(new AppShell());
		return new Window(new AppShell());

	
	
	}
}
