using Tronzelas.Client.ViewModel.EditarPerfil;

namespace Tronzelas.Client.View.EditarPerfil;

public partial class EditarPerfilView : ContentPage
{
	public EditarPerfilView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (EditarPerfilViewModel)BindingContext;

		vm.GetUsuarioCommand.Execute(null);
    }
}