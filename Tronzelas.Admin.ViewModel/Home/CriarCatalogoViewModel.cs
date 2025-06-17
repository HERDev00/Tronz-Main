using System;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Home;

public class CriarCatalogoViewModel(): BindableObject
{
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    private CatalogoDTO catalogo = new();
    public CatalogoDTO Catalogo
    {
        get => catalogo;
        set
        {
            catalogo = value;
            OnPropertyChanged(nameof(Catalogo));
        }
    }
    private FotoDTO foto = new(){FotoPath = "fotoadd.png"};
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

     public ICommand SelecionarFotoCommand => new Command (async () =>
    {
        var img = await MediaPicker.PickPhotoAsync();
        if (img is not null)
        {
            Foto.FotoPath = img.FullPath;
            Catalogo.CatalogoImagem = img.FullPath;
            OnPropertyChanged(nameof(Foto));
        }
    });


   
    public ICommand SubmeterCatalogoCommand => new Command(async () =>
    {
        try
        {
           /* string? id = await SecureStorage.Default.GetAsync("idFuncionario");
            if (string.IsNullOrEmpty(id))
            {
                await Shell.Current.DisplayAlert("Erro", "Os seus dados não foram encontrados", "OK");
                return;
            }*/
            using var formData = new MultipartFormDataContent
            {
                /* --------------------------------------------------------------------------------------------------- */
                // Adicionando dados pessoais do usuario
                { new StringContent(Catalogo.CatalogoTitulo), "Titulo" },
                { new StringContent(Catalogo.CatalogoData.ToString()), "Data" },
                { new StringContent(Catalogo.CatalogoDescricao), "Descricao" },
              
            };
            /* --------------------------------------------------------------------------------------------------- */
            // Adicionando as imagens ao formulário de maneira otimizada
                AdicionarArquivoAoFormData(formData, Catalogo.CatalogoImagem, "Imagem");

        
            /* --------------------------------------------------------------------------------------------------- */
            // Enviando os dados para a API
            var response = await client.PostAsync($"{UrlPath.BaseUrlPath}/criar/catalogo", formData);

            if (response.IsSuccessStatusCode)
            {

                await Shell.Current.DisplayAlert("Sucesso", "Catalogo cadastrado com sucesso!", "OK");
                await Shell.Current.GoToAsync("///HomeView");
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
