using Tronzelas.Admin.ViewModel.Lotes;

namespace Tronzelas.Admin.View.Lotes;

public partial class EditarLoteView : ContentPage
{
	public EditarLoteView()
	{
		InitializeComponent();
	}
	protected override void OnAppearing() 
    {
        base.OnAppearing();
		var vm = (EditarLoteViewModel)BindingContext;
		vm.GetLoteCommand.Execute(null);
    }
}