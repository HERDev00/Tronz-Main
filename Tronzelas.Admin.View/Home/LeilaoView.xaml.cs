using Tronzelas.Admin.ViewModel.Home;

namespace Tronzelas.Admin.View.Home;

public partial class LeilaoView : ContentPage
{
	public LeilaoView()
	{
		InitializeComponent();
	}
	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (LeilaoViewModel)BindingContext;
		vm.ConectarCommand.Execute(null);
	}
}