using Tronzelas.Admin.ViewModel.CriarFuncionario;

namespace Tronzelas.Admin.View.CriarFuncionario;

public partial class DetalhesFuncionarioView : ContentPage
{
	public DetalhesFuncionarioView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (DetalhesFuncionarioViewModel)BindingContext;
		vm.GetFuncionarioCommand.Execute(null);
	}
}