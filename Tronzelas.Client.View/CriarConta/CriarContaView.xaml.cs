using Tronzelas.Client.ViewModel.CriarConta;

namespace Tronzelas.Client.View.CriarConta;

public partial class CriarContaView : ContentPage
{
	public CriarContaView(ViewModel.Service.IMensagem mensagem)
	{
		InitializeComponent();
		BindingContext = new CriarContaViewModel(mensagem);
	}
}