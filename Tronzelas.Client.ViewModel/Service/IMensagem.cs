using System;

namespace Tronzelas.Client.ViewModel.Service;

public interface IMensagem
{

    Task ShortAlert(string titulo, string mensagem);

}
