using Tronzelas.Admin.ViewModel.ListarCliente;

namespace Tronzelas.Admin.View.ListarCliente;

public partial class ListarClienteView : ContentPage
{
	public ListarClienteView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
    {
		base.OnAppearing();
		var vm = (ListarClienteViewModel)BindingContext;

		vm.ListarClienteCommand.Execute(null);
    }
	

}