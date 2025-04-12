using Tronzelas.Admin.View.HomeFuncionario;
using Tronzelas.Admin.View.Configuracoes;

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
		Routing.RegisterRoute(nameof(ConfiguracoesView), typeof(ConfiguracoesView));
		
		
		
		
		
	}

}
