using Tronzelas.Client.ViewModel.Leiloes;

namespace Tronzelas.Client.View.Home;

public partial class LeilaoView : ContentPage
{
	public LeilaoView()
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