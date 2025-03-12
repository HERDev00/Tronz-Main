using Tronzelas.Client.ViewModel.Catalogo;

namespace Tronzelas.Client.View.Catalogo;

public partial class CatalogoView : ContentPage
{
	public CatalogoView()
	{
		InitializeComponent();
	}
	protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (CatalogoViewModel)BindingContext;

		vm.ListarLotesCommand.Execute(null);
    }
}