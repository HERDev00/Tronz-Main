using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Foto;

namespace Tronzelas.Server.Service.Foto;

public class FotoService (IFotoRepository repository) : IFotoService
{
    private readonly IFotoRepository _repository = repository;
    
    public async Task<string> CarregarImagem(FotoDTO foto)
    {
        if (foto == null) return "Erro: Informe os dados da Imagem";
        if (string.IsNullOrEmpty(foto.FotoPath)) return "Erro: Imagem não encontrada";
        if (foto.FotoLoteFk < 1) return "Erro: Lote não encontrado";
        
        var l = new FotoModel()
        {
            Id = foto.FotoId,
            Path = foto.FotoPath,
            LoteFk = foto.FotoLoteFk,
            
        };
        return await _repository.CarregarImagem(l);
    }



    public async Task<string> EliminarImagem(int id)
    {
        if(id > 1)  return "Codigo Inválido";
        var foto = await _repository.BuscarFoto(new FotoModel() { Id = id });
        if(foto is null) return "Erro: Imagem não encontrada";
        return await _repository.EliminarImagem(foto);
    }

    public async Task<IEnumerable<FotoDTO>> ListarImagens(int LoteFk)
    {
        var lista = await _repository.ListarImagens(LoteFk);
       IEnumerable<FotoDTO> response = lista.Select(x => new FotoDTO()
       {
        FotoId = x.Id,
        FotoPath = x.Path,
        
       });
       return response;
    }
}
