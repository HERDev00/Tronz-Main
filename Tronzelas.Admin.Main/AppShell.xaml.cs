using Tronzelas.Admin.View.Home;
using Tronzelas.Admin.View.Configuracoes;
using Tronzelas.Admin.View.ValidarLotes; 
using Tronzelas.Admin.View.Lotes;
using Tronzelas.Admin.View.Clientes;
using Tronzelas.Admin.View.Funcionarios;
using Tronzelas.Admin.View.Leiloes;


namespace Tronzelas.Admin.Main;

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
		Routing.RegisterRoute(nameof(CriarCatalogoView), typeof(CriarCatalogoView));
		Routing.RegisterRoute(nameof(CriarLoteView), typeof(CriarLoteView));
		Routing.RegisterRoute(nameof(CatalogoView), typeof(CatalogoView));
		Routing.RegisterRoute(nameof(LoteView), typeof(LoteView));
		Routing.RegisterRoute(nameof(ClienteView), typeof(ClienteView));
		Routing.RegisterRoute(nameof(CriarFuncionarioView), typeof(CriarFuncionarioView));
		Routing.RegisterRoute(nameof(FuncionarioView), typeof(FuncionarioView));
		Routing.RegisterRoute(nameof(EditarLoteView), typeof(EditarLoteView));
		Routing.RegisterRoute(nameof(LancesView), typeof(LancesView));
		Routing.RegisterRoute(nameof(LeilaoView), typeof(LeilaoView));
		Routing.RegisterRoute(nameof(EditarCatalogoView), typeof(EditarCatalogoView));
	}

}
