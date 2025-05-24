using Tronzelas.Admin.ViewModel.Funcionarios;

namespace Tronzelas.Admin.View.Funcionarios;

public partial class FuncionarioView : ContentPage
{
	public FuncionarioView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (FuncionarioViewModel)BindingContext;
		vm.GetFuncionarioCommand.Execute(null);
	}
}