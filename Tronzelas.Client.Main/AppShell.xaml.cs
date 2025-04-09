
using Tronzelas.Client.View.Home;
using Tronzelas.Client.View.StartingPage;
using Tronzelas.Client.View.LogarConta;
using Tronzelas.Client.View.CriarConta;
using Tronzelas.Client.View.TermosPoliticas;
using Tronzelas.Client.View.MyLotes;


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
		
		Routing.RegisterRoute(nameof(HomeView), typeof(HomeView));
		Routing.RegisterRoute(nameof(LeilaoView), typeof(LeilaoView));
		Routing.RegisterRoute(nameof(MyLotesView), typeof(MyLotesView));
		Routing.RegisterRoute(nameof(SubmeterLoteView), typeof(SubmeterLoteView));
		Routing.RegisterRoute(nameof(CatalogoView), typeof(CatalogoView));
		Routing.RegisterRoute(nameof(LoteView), typeof(LoteView));
		Routing.RegisterRoute(nameof(LogarContaView), typeof(LogarContaView));
		Routing.RegisterRoute(nameof(CriarContaView), typeof(CriarContaView));
		Routing.RegisterRoute(nameof(IdentidadeView), typeof(IdentidadeView));
		Routing.RegisterRoute(nameof(TermosView), typeof(TermosView));

	}
}