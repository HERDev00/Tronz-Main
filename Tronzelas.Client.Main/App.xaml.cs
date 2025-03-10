using Tronzelas.Client.View.Leiloes;
using Tronzelas.Client.ViewModel;

namespace Tronzelas.Client.Main;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPage = new AppShell();
	}
}
