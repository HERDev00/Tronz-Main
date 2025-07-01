using Tronzelas.Client.ViewModel.Home;

namespace Tronzelas.Client.View.Notificacoes;

public partial class NotificacoesView : ContentPage
{
	public NotificacoesView()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var vm = (NotificacaoViewModel)BindingContext;
		vm.ListarNotificacoesCommand.Execute(null);
	}
}