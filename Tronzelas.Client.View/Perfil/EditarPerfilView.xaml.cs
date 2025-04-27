using Tronzelas.Client.ViewModel.Perfil;

namespace Tronzelas.Client.View.Perfil;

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