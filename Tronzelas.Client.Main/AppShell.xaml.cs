using Tronzelas.Client.View.LogarConta;
using Tronzelas.Client.View.CriarConta;
using Tronzelas.Client.View.Leiloes;
using Tronzelas.Client.View.Catalogo;
using Tronzelas.Client.View.Lotes;
using Tronzelas.Client.View.StartingPage;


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
		Routing.RegisterRoute(nameof(StartingPageView), typeof(StartingPageView));
		Routing.RegisterRoute(nameof(LogarContaView), typeof(LogarContaView));
		Routing.RegisterRoute(nameof(CriarContaView), typeof(CriarContaView));
		Routing.RegisterRoute(nameof(LeiloesView), typeof(LeiloesView));
		Routing.RegisterRoute(nameof(CatalogoView), typeof(CatalogoView));
		Routing.RegisterRoute(nameof(LoteView), typeof(LoteView));
		Routing.RegisterRoute(nameof(IdentidadeView), typeof(IdentidadeView));

	}
}