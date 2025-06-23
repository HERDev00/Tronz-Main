using Tronzelas.Admin.ViewModel.Home;

namespace Tronzelas.Admin.View.Home;

public partial class AgendarView : ContentPage
{
	public AgendarView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (AgendarViewModel)BindingContext;
		vm.GetCatalogoCommand.Execute(null);
	}
}