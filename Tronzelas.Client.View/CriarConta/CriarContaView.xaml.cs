
using Tronzelas.Client.ViewModel.CriarConta;
using Tronzelas.Client.ViewModel.INavigationService;

namespace Tronzelas.Client.View.CriarConta;

public partial class CriarContaView : ContentPage
{
	public CriarContaView()
	{
		InitializeComponent();
	}

	public CriarContaView(INavigationServices nav) : this()
	{
		BindingContext = new CriarContaViewModel(nav);
	}
}