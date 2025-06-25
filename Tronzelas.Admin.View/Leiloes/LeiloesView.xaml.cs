using Tronzelas.Admin.ViewModel.Leiloes;

namespace Tronzelas.Admin.View.Leiloes;

public partial class LeiloesView : ContentPage
{
	public LeiloesView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (LeiloesViewModel)BindingContext;
		vm.ListarLeiloesCommand.Execute(null);
	}
}