using Tronzelas.Admin.ViewModel.ValidarLotes;

namespace Tronzelas.Admin.View.ValidarLotes;

public partial class LoteView : ContentPage
{
	public LoteView()
	{
		InitializeComponent();

		 var query = Shell.Current.CurrentState.Location.Query;
        var parameters = System.Web.HttpUtility.ParseQueryString(query);
        var loteIdJson = parameters["LoteIdJson"];
        
        if (BindingContext is LoteViewModel vm)
        {
            vm.LoteIdJson = loteIdJson;
        }
    }
}
