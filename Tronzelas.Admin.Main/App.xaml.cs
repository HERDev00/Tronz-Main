using Microsoft.Maui.Controls.PlatformConfiguration;
using Tronzelas.Admin.View.LogarFuncionario;
namespace Tronzelas.Admin.Main;


public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		MainPage = new AppShell();
		OnStart();
		
	}
	protected override async void OnStart()
	{
			await Shell.Current.GoToAsync($"//{nameof(LogarFuncionarioView)}");
	
	}
}
