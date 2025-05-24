using Tronzelas.Admin.ViewModel.Clientes;

namespace Tronzelas.Admin.View.Clientes;

public partial class ClientesView : ContentPage
{
	public ClientesView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
    {
		base.OnAppearing();
		var vm = (ClientesViewModel)BindingContext;

		vm.ListarClienteCommand.Execute(null);
    }
	

}