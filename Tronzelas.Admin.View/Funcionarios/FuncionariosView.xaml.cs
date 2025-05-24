using Tronzelas.Admin.ViewModel.Funcionarios;

namespace Tronzelas.Admin.View.Funcionarios;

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