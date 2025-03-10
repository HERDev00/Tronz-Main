using Tronzelas.Client.ViewModel.Leiloes;

namespace Tronzelas.Client.View.Leiloes;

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

		vm.ListarCatalogosCommand.Execute(null);
    }
}