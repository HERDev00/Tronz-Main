using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Admin.ViewModel.Base;

namespace Tronzelas.Admin.ViewModel.ValidarLotes
{
    public class ValidarLoteViewModel : BindableObject
    {
        private readonly HttpClient client = new HttpClient();
        private readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

        private string loteIdJson = string.Empty;
        private LoteDTO lote = new LoteDTO();

        public LoteDTO Lote
        {
            get => lote;
            set
            {
                lote = value;
                OnPropertyChanged(nameof(Lote));
                OnPropertyChanged(nameof(CanSave));
                OnPropertyChanged(nameof(CanDelete));
            }
        }

        public string LoteIdJson
        {
            get => loteIdJson;
            set
            {
                loteIdJson = value;
                if (!string.IsNullOrEmpty(loteIdJson))
                {
                    var id = JsonSerializer.Deserialize<int>(loteIdJson);
                    GetLoteCommand.Execute(id);
                }
            }
        }

        public bool CanSave => Lote != null && Lote.LoteId > 0;
        public bool CanDelete => Lote != null && Lote.LoteId > 0;

        public ICommand GetLoteCommand => new Command<int>(async (id) =>
        {
            await GetLote(id);
        });

        public ICommand SaveLoteCommand => new Command(async () =>
        {
            await SaveLote();
        });

        public ICommand DeleteLoteCommand => new Command(async () =>
        {
            await DeleteLote();
        });

        public ICommand GoBackCommand => new Command(async () =>
        {
            await Shell.Current.GoToAsync("..");
        });

        private async Task GetLote(int id)
        {
            try
            {
                var url = $"{UrlPath.BaseUrlPath}/buscar/lote/{id}";
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    using var responseStream = await response.Content.ReadAsStreamAsync();
                    Lote = await JsonSerializer.DeserializeAsync<LoteDTO>(responseStream, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar lote: {ex.Message}");
            }
        }

        private async Task SaveLote()
        {
            try
            {
                var json = JsonSerializer.Serialize(Lote, options);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = $"{UrlPath.BaseUrlPath}/atualizar/lote";
                var response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    await Application.Current.MainPage.DisplayAlert("Sucesso", "Lote atualizado com sucesso!", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Erro", "Falha ao atualizar o lote", "OK");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar lote: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Erro", $"Erro ao salvar: {ex.Message}", "OK");
            }
        }

        private async Task DeleteLote()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Confirmar Exclusão",
                "Tem certeza que deseja excluir este lote? Esta ação não pode ser desfeita.",
                "Sim, Excluir",
                "Cancelar");

            if (!confirm) return;

            try
            {
                var url = $"{UrlPath.BaseUrlPath}/deletar/lote/{Lote.LoteId}";
                var response = await client.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    await Application.Current.MainPage.DisplayAlert("Sucesso", "Lote excluído com sucesso!", "OK");
                    await Shell.Current.GoToAsync("../.."); // Volta duas páginas (para a lista)
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Erro", "Falha ao excluir o lote", "OK");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao excluir lote: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Erro", $"Erro ao excluir: {ex.Message}", "OK");
            }
        }
    }
}   