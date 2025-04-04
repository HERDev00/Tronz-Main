using Tronzelas.Client.ViewModel.Home;

namespace Tronzelas.Client.View.Home;

public partial class CatalogoView : ContentPage
{
	public CatalogoView()
	{
		InitializeComponent();
	}

	 protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (CatalogoViewModel)BindingContext;

		vm.ListarLotesCommand.Execute(null);
    }
}