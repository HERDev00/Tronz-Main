using Tronzelas.Client.ViewModel.Perfil;

namespace Tronzelas.Client.View.Perfil;

public partial class PerfilView : ContentPage
{
	public PerfilView()
	{
		InitializeComponent();
	}
	protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (PerfilViewModel)BindingContext;

		vm.GetUsuarioCommand.Execute(null);
    }
}