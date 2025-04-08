using System.Windows.Input;
using Tronzelas.Client.ViewModel.Home;

namespace Tronzelas.Client.View.Home;

public partial class HomeView : ContentPage
{
	public HomeView()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (HomeViewModel)BindingContext;

		vm.ListarCatalogosCommand.Execute(null);
    }

}