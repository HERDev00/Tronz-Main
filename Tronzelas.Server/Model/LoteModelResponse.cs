
namespace Tronzelas.Server.Model
{
    public class LoteModelResponse
    {
        public LoteModel Lote {get; set;} = new LoteModel();
        public IEnumerable<FotoModel> Fotos { get; set; } = [];
    }
}