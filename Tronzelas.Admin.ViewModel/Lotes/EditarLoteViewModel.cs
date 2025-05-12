using System;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Lotes;
[QueryProperty(nameof(LoteIdJson), "loteIdJson")]
public class EditarLoteViewModel: BindableObject
{
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    private string loteIdJson = string.Empty;
    public string LoteIdJson
    {   
        get => loteIdJson;
        set
        {
            loteIdJson = value;
            OnPropertyChanged(nameof(LoteIdJson));
            if(!string.IsNullOrEmpty(loteIdJson))
            {
                Lote.LoteId =  JsonSerializer.Deserialize<int>(loteIdJson);
            }
        }
    }
    private ObservableCollection<FotoDTO> fotos = [];
    public ObservableCollection<FotoDTO> Fotos 
    {
        get => fotos;
        set
        {
            fotos = value;
            OnPropertyChanged(nameof(Fotos));
        }
    }

    private FotoDTO foto = new();
    public FotoDTO Foto
    {
        get => foto;
        set
        {
            foto = value;
            RemoverFotoCommand.Execute(Foto);
        }
    }

   
    private LoteDTO lote = new LoteDTO();
    public LoteDTO Lote
    {
        get => lote;
        set
        {
            lote = value;
            OnPropertyChanged(nameof(Lote));
        }
    }
    public ICommand GetLoteCommand => new Command(async () =>
    {
        await Get();    
    });

    private async Task Get()
    {
        var url = $"{UrlPath.BaseUrlPath}/Buscar/lote/{Lote.LoteId}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Lote = await JsonSerializer.DeserializeAsync<LoteDTO>(responseStream, options) ?? new LoteDTO();
                if (Lote.Fotos is not null)
                {
                    Fotos = new ObservableCollection<FotoDTO>(Lote.Fotos);
                }
                else
                {
                    Fotos = new ObservableCollection<FotoDTO>();
                }
            }
        }
    }

     public ICommand SelecionarFotoCommand => new Command (async () =>
    {
        var img = await MediaPicker.PickPhotoAsync();
        if (img is not null)
        {
            var foto = new FotoDTO { FotoPath = img.FullPath };
            Fotos.Add(foto);
        }
    });

    public ICommand RemoverFotoCommand => new Command<FotoDTO>( foto =>
    {
        Fotos.Remove(foto);
    });

    public ICommand SubmeterLoteCommand => new Command(async () =>
    {
        try
        {
            var url = $"{UrlPath.BaseUrlPath}/editar/lote";
            var json = JsonSerializer.Serialize(Lote, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var Response = await client.PutAsync(url, content);
            if (Response.IsSuccessStatusCode)
            {
                await EnviarImagens();
                await Shell.Current.DisplayAlert("Sucesso", "Lote editado com sucesso!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                string errorMessage = $"Erro: {Response.StatusCode} - {await Response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "OK");
        }
    });
    private async Task EnviarImagens()
    {
        foreach(var foto in Fotos)
        {
            var fot = Lote.Fotos.FirstOrDefault(f => f.FotoPath == foto.FotoPath);
            if (fot is null)
            {
                using var formData = new MultipartFormDataContent
                {
                    /// Adicionando dados pessoais do usuario
                    { new StringContent(foto.FotoPath), "FotoPath" },
                    { new StringContent(foto.FotoLoteFk.ToString()), "LoteFk" },
                };
                // Adiciona a imagem ao FormDat
                AdicionarArquivoAoFormData(formData, foto.FotoPath, "FotoImagem");
                // Enviando os dados para a API
                var response = await client.PostAsync($"{UrlPath.BaseUrlPath}/carregar/imagem", formData);
                if (!response.IsSuccessStatusCode)
                {
                    string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                    await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
                }
            }

        }
        foreach (var foto in Lote.Fotos)
        {
            var fot = Fotos.FirstOrDefault(f => f.FotoPath == foto.FotoPath);
            if (fot is null)
            {
                var url2 = $"{UrlPath.BaseUrlPath}/excluir/imagem/{foto.FotoId}";
                var Response2 = await client.DeleteAsync(url2);
                if (!Response2.IsSuccessStatusCode)
                {
                    string errorMessage = $"Erro: {Response2.StatusCode} - {await Response2.Content.ReadAsStringAsync()}";
                    await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
                }      
            }
        }

    }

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

    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });
}

