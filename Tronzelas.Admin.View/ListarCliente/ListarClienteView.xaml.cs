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
         if (BindingContext == null)
    	{
         BindingContext = new ListarClienteViewModel(); // Ou sua ViewModel
    	}
    }

}