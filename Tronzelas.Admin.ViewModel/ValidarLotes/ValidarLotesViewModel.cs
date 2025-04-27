using System.Collections.ObjectModel;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Admin.ViewModel.Base;
using System.Text.Json;

namespace Tronzelas.Admin.ViewModel.ValidarLotes
{
  public class ValidarLotesViewModel : BindableObject
    {
        private readonly HttpClient client = new HttpClient();
        private readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

        private ObservableCollection<LoteDTO> lotes = [];
        public ObservableCollection<LoteDTO> Lotes
        {
            get => lotes;
            set
            {
                lotes = value;
                OnPropertyChanged(nameof(Lotes));
            }
        }

        private LoteDTO loteSelecionado = new();
        public LoteDTO LoteSelecionado
        {
            get => loteSelecionado;
            set
            {
                loteSelecionado = value;
                OnPropertyChanged(nameof(LoteSelecionado));
            }
        }

        public ICommand ListarLotesCommand => new Command(async () => await Listar());

        private async Task Listar()
        {
            try
            {
                var url = $"{UrlPath.BaseUrlPath}/listar/lotes";
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    using var responseStream = await response.Content.ReadAsStreamAsync();
                    var todosLotes = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);

                    Lotes = new ObservableCollection<LoteDTO>(
                        todosLotes!.Where(l => l.LoteStatus == false)
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao listar lotes: {ex.Message}");
            }
        }

        public ICommand GotoValidarLoteViewCommand => new Command<int>(async (int id) =>
        {
            if (id > 0)
            {
                var loteIdJson = JsonSerializer.Serialize(id);
                await Shell.Current.GoToAsync($"ValidarValidarLoteView?LoteIdJson={Uri.EscapeDataString(loteIdJson)}");
            }
        });

        public ICommand SelectionChangedCommand => new Command(() =>
        {
            if (LoteSelecionado != null && LoteSelecionado.LoteId > 0)
            {
                GotoValidarLoteViewCommand.Execute(LoteSelecionado.LoteId);
            }

            // Deselecionar após clicar
            LoteSelecionado = null;
        });

        public ICommand GoBackCommand => new Command(async () =>
        {
            await Shell.Current.GoToAsync("..");
        });

        public ValidarLotesViewModel()
        {
            ListarLotesCommand.Execute(null); // já carrega automaticamente
        }
    }
}
