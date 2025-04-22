using Tronzelas.Admin.ViewModel.Home;

namespace Tronzelas.Admin.View.Home;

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

    private void SearchBar_SearchButtonPressed(object sender, EventArgs e)
    {
    }
}