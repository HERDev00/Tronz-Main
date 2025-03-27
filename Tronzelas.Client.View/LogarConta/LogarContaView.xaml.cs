using Tronzelas.Client.ViewModel.INavigationService;
using Tronzelas.Client.ViewModel.LogarConta;

namespace Tronzelas.Client.View.LogarConta
{
	public partial class LogarContaView : ContentPage
	{
		public LogarContaView()
		{
			InitializeComponent();
			
		}

		public LogarContaView(INavigationServices nav) : this()
		{

			BindingContext = new LogarContaViewModel(nav);
		}
	}
}