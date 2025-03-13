using Tronzelas.Client.View.CriarConta;
using Tronzelas.Client.View.Leiloes;
using Tronzelas.Client.View.LogarConta;
using Tronzelas.Client.ViewModel;
using Tronzelas.Client.ViewModel.Service;

namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App(IMensagem mensagem)
	{
		InitializeComponent();

		MainPage = new LogarContaView(mensagem);
	}
}
