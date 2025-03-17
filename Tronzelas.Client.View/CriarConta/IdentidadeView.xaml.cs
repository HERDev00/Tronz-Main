using Tronzelas.Client.ViewModel.CriarConta;

namespace Tronzelas.Client.View.CriarConta;

public partial class IdentidadeView : ContentPage
{
	public IdentidadeView()
	{
		InitializeComponent();
	}
	public void OnBiFrontTapped(object sender, EventArgs e)
	{
		IdentidadeViewModel vm = (IdentidadeViewModel)BindingContext;
		vm.BiFrontColor = "#FF0000";
		vm.BiBackColor = "#FFFFFF";
		vm.RostoColor = "#FFFFFF";
	}

	public void OnBiBackTapped(object sender, EventArgs e)
	{
		IdentidadeViewModel vm = (IdentidadeViewModel)BindingContext;
		vm.BiFrontColor = "#FFFFFF";
		vm.BiBackColor = "#FF0000";
		vm.RostoColor = "#FFFFFF";
	}

	
}