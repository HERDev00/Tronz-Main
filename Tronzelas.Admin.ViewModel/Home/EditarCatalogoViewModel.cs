using System;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Home;

[QueryProperty(nameof(CatalogoIdJson), "CatalogoIdJson")]

public class EditarCatalogoViewModel : BindableObject
{

    HttpClient Admin = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

    CatalogoDTO catalogo = new CatalogoDTO();
    public CatalogoDTO Catalogo
    {
        get => catalogo;
        set
        {
            catalogo = value;
            OnPropertyChanged(nameof(Catalogo));
        }
    }
    
     private NotificacaoDTO notificao = new();
    public NotificacaoDTO Notificacao
    {
        get => notificao;
        set
        {
            notificao = value;
            OnPropertyChanged(nameof(Notificacao));
        }
    }

     private FotoDTO foto = new() { FotoPath = "fotoadd.png" };
    public FotoDTO Foto
    {
        get => foto;
        set
        {
            foto = value;
            SelecionarFotoCommand.Execute(Foto);
            OnPropertyChanged(nameof(Foto));
        }
    }
    private List<string> statusList = new List<string>
    {
        "Agendado",
        "Em Andamento",
        "Concluído",
        "Cancelado"
    };
    public List<string> StatusList
    {
        get => statusList;
        set
        {
            statusList = value;
            OnPropertyChanged(nameof(StatusList));
        }
    }
    private string status = string.Empty;
    public string Status
    {
        get => status;
        set
        {
            status = value;
            OnPropertyChanged(nameof(Status));
        }
    }

    public ICommand SelecionarFotoCommand => new Command(async () =>
    {
        var img = await MediaPicker.PickPhotoAsync();
        if (img is not null)
        {
            Foto.FotoPath = img.FullPath;
            Catalogo.CatalogoImagem = img.FullPath;
            OnPropertyChanged(nameof(Foto));
        }
    });

    string catalogoIdJson = string.Empty;
    public string CatalogoIdJson
    {
        get => catalogoIdJson;
        set
        {
            catalogoIdJson = value;
            if (!string.IsNullOrEmpty(catalogoIdJson))
                Catalogo.CatalogoId = JsonSerializer.Deserialize<int>(catalogoIdJson);
        }
    }

    public ICommand VoltarCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });

    public ICommand GetCatalogoCommand => new Command(async () =>
    {
        await GetCatalogo();
    });

    private async Task GetCatalogo()
    {
        var url = $"{UrlPath.BaseUrlPath}/visualizar/catalogo/{Catalogo.CatalogoId}";
        var response = await Admin.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            using (var responseStream = await response.Content.ReadAsStreamAsync())
            {
                Catalogo = await JsonSerializer.DeserializeAsync<CatalogoDTO>(responseStream, options) ?? new CatalogoDTO();
            }
        }
    }
    
    public ICommand NotificarUsuarioCommand => new Command(async () =>
    {
        await NotificarUsuarios();
    });

    public async Task NotificarUsuarios()
    {
        if (Catalogo.CatalogoStatus == "agendado")
        {

            Notificacao.NotificacaoMensagem = $"Novo Catálogo:{Catalogo.CatalogoTitulo} Agendado";
            Notificacao.NotificacaoData = DateTime.Now;
            Notificacao.NotificacaoEmissor = "Administração Tronzelas";
            Notificacao.NotificacaoFuncionarioFk = 11;
            Notificacao.NotificacaoClienteFk = 5;


            var url = $"{UrlPath.BaseUrlPath}/notificar/usuario";
            var json = JsonSerializer.Serialize<NotificacaoDTO>(Notificacao, options);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await Admin.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Sucesso", "Notificação enviada com sucesso", "Ok");
            }
            else
            {
                string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
            }
        }
        else if (Catalogo.CatalogoStatus == "Encerrado")
        {
            Notificacao.NotificacaoMensagem = $"O Catálogo:{Catalogo.CatalogoTitulo} foi encerrado ";
            Notificacao.NotificacaoData = DateTime.Now;
            Notificacao.NotificacaoEmissor = "Administração Tronzelas";
            Notificacao.NotificacaoFuncionarioFk = 11;
            Notificacao.NotificacaoClienteFk = 5;

             var notificar = new NotificacaoDTO
            {
                NotificacaoMensagem = Notificacao.NotificacaoMensagem,
                NotificacaoData = Notificacao.NotificacaoData,
                NotificacaoEmissor = Notificacao.NotificacaoEmissor,
                NotificacaoFuncionarioFk = Notificacao.NotificacaoFuncionarioFk,
                NotificacaoClienteFk = Notificacao.NotificacaoClienteFk
            };

            var url = $"{UrlPath.BaseUrlPath}/notificar/usuario";
            var json = JsonSerializer.Serialize<NotificacaoDTO>(notificar, options);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await Admin.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Sucesso", "Notificação enviada com sucesso", "Ok");
            }
            else
            {
                string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
            }
        }
        else if (Catalogo.CatalogoStatus == "a decorrer")
        {
            Notificacao.NotificacaoMensagem = $"O Catálogo:{Catalogo.CatalogoTitulo} foi iniciado";
            Notificacao.NotificacaoData = DateTime.Now;
            Notificacao.NotificacaoEmissor = "Administração Tronzelas";
            Notificacao.NotificacaoFuncionarioFk = 11;
            Notificacao.NotificacaoClienteFk = 5;

            var notificar = new NotificacaoDTO
            {
                NotificacaoMensagem = Notificacao.NotificacaoMensagem,
                NotificacaoData = Notificacao.NotificacaoData,
                NotificacaoEmissor = Notificacao.NotificacaoEmissor,
                NotificacaoFuncionarioFk = Notificacao.NotificacaoFuncionarioFk,
                NotificacaoClienteFk = Notificacao.NotificacaoClienteFk
            };

            var url = $"{UrlPath.BaseUrlPath}/notificar/usuario";
            var json = JsonSerializer.Serialize<NotificacaoDTO>(notificar, options);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await Admin.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Sucesso", "Notificação enviada com sucesso", "Ok");
            }
            else
            {
                string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
            }
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", "Status do catálogo inválido para notificação", "Ok");
        }
    
    }

     public ICommand AgendarCatalogoCommand => new Command(async () =>
    {
        try
        {
            switch (Status)
            {
                case "Agendado":
                    Catalogo.CatalogoStatus = "agendado";
                    break;
                case "Em Andamento":
                    Catalogo.CatalogoStatus = "em andamento";
                    break;
                case "Encerrado":
                    Catalogo.CatalogoStatus = "encerrado";
                    break;
                default:
                    Catalogo.CatalogoStatus = "Agendado"; // Default status
                    break;
            }
            
            if (Catalogo.CatalogoId < 1)
                await Shell.Current.DisplayAlert("Erro", "catalogo not found", "Ok"); 
                
             using var formData = new MultipartFormDataContent
            {
                 /* --------------------------------------------------------------------------------------------------- */
                 // Adicionando dados pessoais do usuario
                {new StringContent(Catalogo.CatalogoId.ToString()), "Id"},
                { new StringContent(Catalogo.CatalogoTitulo), "Titulo" },
                { new StringContent(Catalogo.CatalogoData.ToString()), "Data" },
                { new StringContent(Catalogo.CatalogoDescricao), "Descricao" },
                {new StringContent(Catalogo.CatalogoStatus), "Status"},

          };

          AdicionarArquivoAoFormData(formData, Catalogo.CatalogoImagem, "Imagem");





          var Response = await Admin.PutAsync($"{UrlPath.BaseUrlPath}/editar/catalogo", formData);

          if (Response.IsSuccessStatusCode)
          {
              await Shell.Current.DisplayAlert("Sucesso", "Catalogo agendado com sucesso", "Ok");
              Catalogo.CatalogoStatus = "agendado";
              await  NotificarUsuarios();
              await Shell.Current.GoToAsync("..");
              return;
          }
          else
          {
              string errorMessage = $"Erro: {Response.StatusCode} - {await Response.Content.ReadAsStringAsync()}";
              await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
          }

      }
      catch (Exception ex) when (ex is NullReferenceException || ex is ArgumentException)
      {
          await Shell.Current.DisplayAlert("Erro", $"Erro de dados: {ex.Message}", "Ok");
      }
      catch (Exception ex)
      {
          await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "Ok");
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

    

}
