using Tronzelas.Client.View.StartingPage;
using Tronzelas.Client.View.LogarConta;
using Tronzelas.Client.View.CriarConta;
using Tronzelas.Client.ViewModel.INavigationService;
using Tronzelas.Client.View.TermosPoliticas;

namespace Tronzelas.Client.Main;


public partial class StartShell : Shell
{
	public StartShell()
	{
		InitializeComponent();
		RegistrarRotas();
	}
	protected override void OnNavigating(ShellNavigatingEventArgs args)
	{
		base.OnNavigating(args);
	}
	private void RegistrarRotas()
	{
		Routing.RegisterRoute(nameof(LogarContaView), typeof(LogarContaView));
		Routing.RegisterRoute(nameof(CriarContaView), typeof(CriarContaView));
		Routing.RegisterRoute(nameof(IdentidadeView), typeof(IdentidadeView));
		Routing.RegisterRoute(nameof(TermosView), typeof(TermosView));
	}
}