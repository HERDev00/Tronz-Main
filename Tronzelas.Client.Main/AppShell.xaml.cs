
using Tronzelas.Client.View.Home;
using Tronzelas.Client.View.LogarConta;
using Tronzelas.Client.View.MyLotes;
using Tronzelas.Client.View.Paymant;
using Tronzelas.Client.View.PoliticasPrivac;
using Tronzelas.Client.View.CriarConta;
using Tronzelas.Client.View.Termos;
using Tronzelas.Client.View.EditarPerfil;


namespace Tronzelas.Client.Main;

public partial class AppShell : Shell
{
	public AppShell()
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
		
		Routing.RegisterRoute(nameof(LeilaoView), typeof(LeilaoView));
		Routing.RegisterRoute(nameof(MyLotesView), typeof(MyLotesView));
		Routing.RegisterRoute(nameof(SubmeterLoteView), typeof(SubmeterLoteView));
		Routing.RegisterRoute(nameof(CatalogoView), typeof(CatalogoView));
		Routing.RegisterRoute(nameof(LoteView), typeof(LoteView));
		Routing.RegisterRoute(nameof(LogarContaView), typeof(LogarContaView));
		Routing.RegisterRoute(nameof(CriarContaView), typeof(CriarContaView));
		Routing.RegisterRoute(nameof(IdentidadeView), typeof(IdentidadeView));
		Routing.RegisterRoute(nameof(PoliticasView), typeof(PoliticasView));
		Routing.RegisterRoute(nameof(PaymantPage), typeof(PaymantPage));
		Routing.RegisterRoute(nameof(TermosView), typeof(TermosView));
		Routing.RegisterRoute(nameof(EditarPerfilView), typeof(EditarPerfilView));
		

	}
}