using Tronzelas.Admin.ViewModel.Home;

namespace Tronzelas.Admin.View.Home;

public partial class LoteView : ContentPage
{
	public LoteView()
	{
		InitializeComponent();
	}
	protected override void OnAppearing() 
    {
        base.OnAppearing();
		var vm = (LoteViewModel)BindingContext;
		vm.GetLoteCommand.Execute(null);
    }

}