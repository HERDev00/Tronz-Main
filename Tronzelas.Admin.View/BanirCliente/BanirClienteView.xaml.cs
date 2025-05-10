using Tronzelas.Admin.ViewModel.BanirCliente;


namespace Tronzelas.Admin.View.BanirClienteView;

public partial class BanirClienteView : ContentPage
{
	public BanirClienteView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (BanirClienteViewModel)BindingContext;
		vm.GetClienteCommand.Execute(null);
	}
}