using Tronzelas.Admin.ViewModel.CriarFuncionario;

namespace Tronzelas.Admin.View.CriarFuncionario;

public partial class FuncionariosView : ContentPage
{
	public FuncionariosView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (FuncionariosViewModel)BindingContext;

		vm.FuncionariosCommand.Execute(null);
    }
}