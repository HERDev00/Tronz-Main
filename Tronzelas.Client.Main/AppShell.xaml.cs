
using Tronzelas.Client.View.Leiloes;
using Tronzelas.Client.View.Catalogo;
using Tronzelas.Client.View.Lotes;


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
		
		Routing.RegisterRoute(nameof(LeiloesView), typeof(LeiloesView));
		Routing.RegisterRoute(nameof(CatalogoView), typeof(CatalogoView));
		Routing.RegisterRoute(nameof(LoteView), typeof(LoteView));


	}
}