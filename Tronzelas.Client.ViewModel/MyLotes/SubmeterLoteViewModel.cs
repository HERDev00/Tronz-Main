using System;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.MyLotes;

public class SubmeterLoteViewModel(): BindableObject
{
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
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

     public ICommand SelecionarFotoCommand => new Command(async () =>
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
        IsLoading = true;
        try
        {
            string? id = await SecureStorage.Default.GetAsync("idUsuario");
            if (string.IsNullOrEmpty(id))
            {
                await Shell.Current.DisplayAlert("Erro", "Os seus dados não foram encontrados", "OK");
                return;
            }
            using var formData = new MultipartFormDataContent
            {
                /* --------------------------------------------------------------------------------------------------- */
                // Adicionando dados pessoais do usuario
                { new StringContent(Lote.LoteMarca), "Marca" },
                { new StringContent(Lote.LoteModelo), "Modelo" },
                { new StringContent(Lote.LoteFabricante), "Fabricante" },
                { new StringContent(Lote.LoteMatricula), "Matricula" },
                { new StringContent(Lote.LoteMudancas), "Mudancas" },
                { new StringContent(Lote.LoteTipodemotor), "Tipodemotor" },
                { new StringContent(Lote.LoteTipodecarro), "Tipodecarro" },
                { new StringContent(Lote.LoteEstadodoveiculo), "Estadodoveiculo" },
                { new StringContent(Lote.LoteCor), "Cor" },
                { new StringContent(Lote.LotePrecobase.ToString()), "Precobase" },
                { new StringContent(Lote.LoteNotas), "Notas" },
                { new StringContent(1.ToString()), "CatalogoFk" },
                { new StringContent(id), "VendedorFk" },
                { new StringContent("false"), "Status" },
            };
            /* --------------------------------------------------------------------------------------------------- */
            // Adicionando as imagens ao formulário de maneira otimizada
            foreach (var foto in Fotos)
            {

                if (string.IsNullOrEmpty(foto.FotoPath) || !File.Exists(foto.FotoPath))
                    break; // Ignora se o caminho da foto for inválido ou não existir

                // Adiciona a imagem ao FormData
                AdicionarArquivoAoFormData(formData, foto.FotoPath, $"Fotos[{Fotos.IndexOf(foto)}]");

            }

            /* --------------------------------------------------------------------------------------------------- */
            // Enviando os dados para a API
            var response = await client.PostAsync($"{UrlPath.BaseUrlPath}/cadastrar/lote", formData);

            if (response.IsSuccessStatusCode)
            {

                await Shell.Current.DisplayAlert("Sucesso", "Lote cadastrado com sucesso!", "OK");
                await Shell.Current.GoToAsync("MyLotesView");
            }
            else
            {

                string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");

            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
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

    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });
}
