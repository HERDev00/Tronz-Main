using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Foto;

    public interface IFotoRepository 
    {
        
        Task<string> CarregarImagem(FotoModel foto);
        Task<IEnumerable<FotoModel>> ListarImagens(int LoteFk);
        Task<FotoModel?> BuscarFoto(FotoModel foto);
        Task<string> EliminarImagem(FotoModel foto);
    }
