using Tronzelas.Client.ViewModel.MyLotes;

namespace Tronzelas.Client.View.MyLotes;

public partial class MyLotesView : ContentPage
{
	public MyLotesView()
	{
		InitializeComponent();
	}

	  protected override void OnAppearing()
    {
        base.OnAppearing();
		var vm = (MyLotesViewModel)BindingContext;

		vm.ListarLotesCommand.Execute(null);
    }
}