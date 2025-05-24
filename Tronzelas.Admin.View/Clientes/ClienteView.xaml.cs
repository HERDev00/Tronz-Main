using Tronzelas.Admin.ViewModel.Clientes;


namespace Tronzelas.Admin.View.Clientes;

public partial class ClienteView : ContentPage
{
	public ClienteView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (ClienteViewModel)BindingContext;
		vm.GetClienteCommand.Execute(null);
	}
}