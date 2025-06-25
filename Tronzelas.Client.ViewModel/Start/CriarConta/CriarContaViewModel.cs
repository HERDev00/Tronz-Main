using System;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;
using System.Collections.ObjectModel;

namespace Tronzelas.Client.ViewModel.Start.CriarConta;
[QueryProperty(nameof(UsuarioJson), "usuarioJson")]
public class CriarContaViewModel (): BindableObject
{
    public ObservableCollection<Pais> Paises { get; } 
    = new ObservableCollection<Pais>(PaisService.Paises);
    readonly HttpClient client = new();
    private ClienteDTO usuario = new();
    public ClienteDTO Usuario
    {
        get => usuario;
        set
        {
            usuario = value;
            OnPropertyChanged(nameof(Usuario));
        }
    }
    private string usuarioJson = string.Empty;
    public string UsuarioJson
    {   
        get => UsuarioJson;
        set
        {
            usuarioJson = value;
            if(!string.IsNullOrEmpty(usuarioJson))
            {
            Usuario = JsonSerializer.Deserialize<ClienteDTO>(usuarioJson) ?? new ClienteDTO();

            }
        }
    }

    private Pais paisSelecionado = new(string.Empty, string.Empty);
    public Pais PaisSelecionado
    {
        get => paisSelecionado;
        set
        {
            paisSelecionado = value;
            Usuario.ClientePais = paisSelecionado.Nome;
            OnPropertyChanged(nameof(PaisSelecionado));
        }
    }

    private Pais codigoSelecionado = new ("Angola", "+244");
    public Pais CodigoSelecionado
    {
        get => codigoSelecionado;
        set
        {
            codigoSelecionado = value;
            OnPropertyChanged(nameof(CodigoSelecionado));
        }
    }
    private string check1 = "unchecked.png";
    public string Check1
    {
        get => check1;
        set
        {
            check1 = value;
            OnPropertyChanged(nameof(Check1));
        }
    }
    
    private string check2 = "unchecked.png";
    public string Check2
    {
        get => check2;
        set
        {
            check2 = value;
            OnPropertyChanged(nameof(Check2));
        }
    }
    private string senhaAlert = string.Empty;
    public string SenhaAlert
    {
        get => senhaAlert;
        set
        {
            senhaAlert = value;
            OnPropertyChanged(nameof(SenhaAlert));
        }
    } 
    private string senha = string.Empty;
    public string Senha
    {
        get => senha;
        set
        {
            senha = value;
            if (string.IsNullOrEmpty(senha))
            {
                SenhaAlert = String.Empty;
                OnPropertyChanged(nameof(Senha));
                return;
            }
            if (senha.Length < 6)
            {
                SenhaAlert = "A senha deve ter pelo menos 6 caracteres";
                OnPropertyChanged(nameof(Senha));
                return;
            }
            if (!senha.Any(char.IsUpper))
            {
                SenhaAlert = "A senha deve conter pelo menos uma letra maiúscula";
                OnPropertyChanged(nameof(Senha));
                return;
            }
            if (!senha.Any(char.IsDigit))
            {
                SenhaAlert = "A senha deve conter pelo menos um número";
                OnPropertyChanged(nameof(Senha));
                return;
            }
            if (!string.IsNullOrEmpty(senha))
            {
                SenhaAlert = string.Empty;
                Usuario.ClienteSenha = senha;
                return;
            }
            
            OnPropertyChanged(nameof(Senha));
        }
    }
    private string biAlert = string.Empty;
    public string BiAlert
    {
        get => biAlert;
        set
        {
            biAlert = value;
            OnPropertyChanged(nameof(BiAlert));
        }
    }
    private string bi = string.Empty;
    public string Bi
    {
        get => bi;
        set
        {
            bi = value;
            if (string.IsNullOrEmpty(bi))
            {
                BiAlert = String.Empty;
                OnPropertyChanged(nameof(Bi));
                return;
            }
            if (!ValidadorBI.ValidarBI(bi))
            {
                BiAlert = "O BI é inválido";
                OnPropertyChanged(nameof(Bi));
                return;
            }
            BiAlert = string.Empty;
            Usuario.ClienteBI = bi;
            OnPropertyChanged(nameof(Bi));
        }
    }
    private string confirmarSenhaAlert = string.Empty;
    public string ConfirmarSenhaAlert
    {
        get => confirmarSenhaAlert;
        set
        {
            confirmarSenhaAlert = value;
            OnPropertyChanged(nameof(ConfirmarSenhaAlert));
        }
    } 
    private string confirmarSenha = string.Empty;
    public string ConfirmarSenha
    {
        get => confirmarSenha;
        set
        {
            confirmarSenha = value;
            if(!string.IsNullOrEmpty(confirmarSenha) && confirmarSenha != Senha)
            {
                ConfirmarSenhaAlert = "As senhas não coincidem";
            }
            else
            {
                ConfirmarSenhaAlert = string.Empty;
            }
            OnPropertyChanged(nameof(ConfirmarSenha));
        }
    }
    private string senhaVisibilidade = "hide.png";
    public string SenhaVisibilidade
    {
        get => senhaVisibilidade;
        set
        {
            senhaVisibilidade = value;
            OnPropertyChanged(nameof(SenhaVisibilidade));
        }
    }
    private string confirmarSenhaVisibilidade = "hide.png";
    public string ConfirmarSenhaVisibilidade
    {
        get => confirmarSenhaVisibilidade;
        set
        {
            confirmarSenhaVisibilidade = value;
            OnPropertyChanged(nameof(ConfirmarSenhaVisibilidade));
        }
    }
    private string isSenhaVisivel = "True";
    public string IsSenhaVisivel
    {
        get => isSenhaVisivel;
        set
        {
            isSenhaVisivel = value;
            OnPropertyChanged(nameof(IsSenhaVisivel));
        }
    }
    private string isConfirmarSenhaVisivel = "True";
    public string IsConfirmarSenhaVisivel
    {
        get => isConfirmarSenhaVisivel;
        set
        {
            isConfirmarSenhaVisivel = value;
            OnPropertyChanged(nameof(IsConfirmarSenhaVisivel));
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

    public ICommand CriarContaCommand => new Command(async () =>
    {
        IsLoading = true;
        try
        {
            if (Check1 == "unchecked.png")
            {
                IsLoading = false;
                await Shell.Current.DisplayAlert("Erro", "Você precisa aceitar os termos de uso e política de privacidade", "OK");
                return;
            }
            if (SenhaAlert != string.Empty)
            {
                IsLoading = false;
                await Shell.Current.DisplayAlert("Erro", SenhaAlert, "OK");
                return;
            }
            if (ConfirmarSenhaAlert != string.Empty)
            {
                IsLoading = false;
                await Shell.Current.DisplayAlert("Erro", ConfirmarSenhaAlert, "OK");
                return;
            }
            if (BiAlert != string.Empty)
            {
                IsLoading = false;
                await Shell.Current.DisplayAlert("Erro", BiAlert, "OK");
                return;
            }
            using var formData = new MultipartFormDataContent
            {
                /* --------------------------------------------------------------------------------------------------- */
                // Adicionando dados pessoais do usuario
                { new StringContent(Usuario.ClienteNome), "Nome" },
                { new StringContent(Usuario.ClienteEmail), "Email" },
                { new StringContent(CodigoSelecionado.CodigoTelefonico + Usuario.ClienteTelefone), "Telefone" },
                { new StringContent(Usuario.ClienteSenha), "Senha" },
                { new StringContent(PaisSelecionado.Nome), "Pais" },
                { new StringContent(Usuario.ClienteBI), "BI" },
            };
            /* --------------------------------------------------------------------------------------------------- */
            // Adicionando as imagens ao formulário de maneira otimizada
            AdicionarArquivoAoFormData(formData, Usuario.ClienteImgrosto, "Rosto");
            AdicionarArquivoAoFormData(formData, Usuario.ClienteImgbifront, "BilheteFrente");
            AdicionarArquivoAoFormData(formData, Usuario.ClienteImgbiback, "BilheteVerso");
            /* --------------------------------------------------------------------------------------------------- */
            // Enviando os dados para a API
            var response = await client.PostAsync($"{UrlPath.BaseUrlPath}/criar/conta", formData);

            if (response.IsSuccessStatusCode)
            {
                IsLoading = false;
                await Shell.Current.DisplayAlert("Sucesso", "Conta criada com sucesso!", "OK");
                await SecureStorage.Default.SetAsync("emailUsuario", Usuario.ClienteEmail);
                await Shell.Current.GoToAsync("///HomeView");
            }
            else
            {
                IsLoading = false;
                string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");

            }

        }
        catch (Exception ex)
        {
            IsLoading = false;
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "OK");
        }
    });

    private void AdicionarArquivoAoFormData(MultipartFormDataContent formData, string caminho, string nomeCampo)
    {
        if (!string.IsNullOrEmpty(caminho) && File.Exists(caminho))
        {
            var mimeType = ObterTipoMime(caminho);
            var imagemStream = new StreamContent(File.OpenRead(caminho));
            imagemStream.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
            formData.Add(imagemStream, nomeCampo, Path.GetFileName(caminho));
        }
    }

    // Método auxiliar para determinar o tipo MIME com base na extensão do arquivo
    private string ObterTipoMime(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            ".tiff" => "image/tiff",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream", // Padrão para tipos desconhecidos
        };
    }

   

    public ICommand CheckCommand => new Command<string>( (string check) =>
    {
        if(check == "Check1")
        {
            Check1 = Check1 == "unchecked.png" ? "checked.png" : "unchecked.png";
        }
        else
        {
            Check2 = Check2 == "unchecked.png" ? "checked.png" : "unchecked.png";
        }
        
    });
    public ICommand MostrarSenhaCommand => new Command<string>((string senha) =>
    {
        if (senha == "Senha")
        {
            SenhaVisibilidade = SenhaVisibilidade == "show.png" ? "hide.png" : "show.png";
            IsSenhaVisivel = IsSenhaVisivel == "True" ? "False" : "True";
        }
        else
        {
            ConfirmarSenhaVisibilidade = ConfirmarSenhaVisibilidade == "show.png" ? "hide.png" : "show.png";
            IsConfirmarSenhaVisivel = IsConfirmarSenhaVisivel == "True" ? "False" : "True";
        }

        OnPropertyChanged(senha == "Senha" ? nameof(SenhaVisibilidade) : nameof(ConfirmarSenhaVisibilidade));
        OnPropertyChanged(senha == "Senha" ? nameof(IsSenhaVisivel) : nameof(IsConfirmarSenhaVisivel));
    });
    

    public ICommand GoToLogarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("LogarContaView");
    });

    public ICommand GotoIdentidadeView => new Command(async () =>
    {
        var usuarioJson = JsonSerializer.Serialize(Usuario);
        await Shell.Current.GoToAsync($"IdentidadeView?usuarioJson={Uri.EscapeDataString(usuarioJson)}");
    });
    
    public ICommand GoToTermosView => new Command(async () =>
    {
       
        await Shell.Current.GoToAsync($"TermosView");
    });

  

}


