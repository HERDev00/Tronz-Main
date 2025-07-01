using Tronzelas.Admin.ViewModel.Home;

namespace Tronzelas.Admin.View.Home;

public partial class EditarCatalogoView : ContentPage
{
	public EditarCatalogoView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (EditarCatalogoViewModel)BindingContext;
		vm.GetCatalogoCommand.Execute(null);
	}
}