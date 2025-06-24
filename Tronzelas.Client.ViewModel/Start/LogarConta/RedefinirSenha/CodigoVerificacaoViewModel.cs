using System;
using System.Windows.Input;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Start.LogarConta.RedefinirSenha;
[QueryProperty(nameof(Busca), "Busca")]
public class CodigoVerificacaoViewModel () : BindableObject
{
    private int _attempts;
    public int Attempts
    {
        get => _attempts;
        set
        {
            _attempts = value;
            OnPropertyChanged(nameof(Attempts));
        }
    }
    private string codigo = string.Empty;
    public string Codigo
    {
        get => codigo;
        set
        {
            codigo = value;
            OnPropertyChanged(nameof(Codigo));
        }
    }
     private bool isLoading { get; set; } = false;
    public bool IsLoading
    {
        get => isLoading;
        set
        {
            isLoading = value;
            OnPropertyChanged(nameof(IsLoading));
        }
    }
    private string busca = string.Empty;

    public string Busca
    {
        get => busca;
        set
        {
            busca = value;
            OnPropertyChanged(nameof(Busca));
        }

    }

     public ICommand VerifyResetCodeCommand => new Command(async () =>
{
    if (string.IsNullOrEmpty(Codigo))
    {
        await Shell.Current.DisplayAlert("Erro", "Por favor, insira o código de redefinição.", "Ok");
        return;
    }
    IsLoading = true;
    bool isValid = await VerifyWithLimitAsync(await SecureStorage.GetAsync("userId") ?? string.Empty, Codigo);
    IsLoading = false;

    if (isValid)
    {
        await Shell.Current.GoToAsync($"RedefinirSenhaView?Busca={Busca}");
    }
    else
    {
        await Shell.Current.DisplayAlert("Erro", "Código inválido ou expirado. Tente novamente.", "Ok");
    }
});
    public async Task<bool> VerifyWithLimitAsync(string userId, string code)
    {
        if (Attempts >= 5) return false;

        bool valid = await SecureResetCodeManager.VerifyResetCodeAsync(userId, code);
        if (!valid) Attempts++;

        return valid;
    }
}
