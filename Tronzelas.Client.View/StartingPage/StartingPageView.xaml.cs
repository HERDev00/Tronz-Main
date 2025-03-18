using Tronzelas.Client.View.Leiloes;

namespace Tronzelas.Client.View.StartingPage;

public partial class StartingPageView : ContentPage
{
	public StartingPageView()
	{
		InitializeComponent();
	}
	/*protected override async void OnAppearing()
	{
		string emailUsuario = await SecureStorage.Default.GetAsync("emailUsuario");
		if (emailUsuario != null)
		{
			await Shell.Current.GoToAsync($"//{nameof(LeiloesView)}");
		}
		else
		{
			await Shell.Current.GoToAsync($"//{nameof(StartingPageView)}");
		}
	}*/
}