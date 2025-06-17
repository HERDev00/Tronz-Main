using Tronzelas.Admin.ViewModel.Leiloes;

namespace Tronzelas.Admin.View.Leiloes;

public partial class LancesView : ContentPage
{
	public LancesView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (LancesViewModel)BindingContext;
		vm.ConectarCommand.Execute(null);
	}
}