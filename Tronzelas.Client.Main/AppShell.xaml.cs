using Tronzelas.Client.View.CriarConta;
using Tronzelas.Client.View.Leiloes;

namespace Tronzelas.Client.Main;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		RegistrarRotas();
	}

	private void RegistrarRotas()
	{
		Routing.RegisterRoute(nameof(CriarContaView), typeof(CriarContaView));
		Routing.RegisterRoute(nameof(LeiloesView), typeof(LeiloesView));
	}
}