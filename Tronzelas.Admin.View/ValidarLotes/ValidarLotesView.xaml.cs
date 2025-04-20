using Tronzelas.Admin.ViewModel.ValidarLotes;

namespace Tronzelas.Admin.View.ValidarLotes;

public partial class ValidarLotesView : ContentPage
{
	public ValidarLotesView()
	{
		InitializeComponent();
	}

	 protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (ValidarLotesViewModel)BindingContext;

		vm.ListarLotesCommand.Execute(null);
    }
}