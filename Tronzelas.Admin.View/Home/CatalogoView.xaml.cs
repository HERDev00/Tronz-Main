using Tronzelas.Admin.ViewModel.Home;

namespace Tronzelas.Admin.View.Home;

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