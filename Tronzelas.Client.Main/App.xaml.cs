using Tronzelas.Client.View;
using Tronzelas.Client.ViewModel.Service;

namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App(IMensagem mensagem)
	{
		InitializeComponent();

		MainPage = new Login(mensagem);
	}
}
