using System;
//using Tronzelas.Client.ViewModel.Service;

namespace Tronzelas.Client.Main.Service;

public class Mensagem //: IMensagem
{
    public async Task ShortAlert(string titulo, string mensagem)
    {
        await App.Current!.MainPage!.DisplayAlert(titulo, mensagem, "Ok");
    }
}
