using Tronzelas.Admin.ViewModel.Lotes;

namespace Tronzelas.Admin.View.Lotes;

public partial class LotesView : ContentPage
{
	public LotesView()
	{
		InitializeComponent();
	}
	protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (LotesViewModel)BindingContext;

		vm.ListarLotesCommand.Execute(null);
    }
}