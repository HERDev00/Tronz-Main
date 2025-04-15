using Tronzelas.Client.ViewModel.Home;

namespace Tronzelas.Client.View.Home;

public partial class LeilaoView : ContentPage
{
	public LeilaoView()
	{
		InitializeComponent();
		var vm = (LeilaoViewModel)BindingContext;
		vm.ConectarCommand.Execute(null);

	}

	protected override void OnAppearing()
	{
		/*base.OnAppearing();
		var vm = (LeilaoViewModel)BindingContext;
		vm.GetLoteCommand.Execute(null);*/
	}
}