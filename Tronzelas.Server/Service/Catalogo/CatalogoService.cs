using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Catalogo;

namespace Tronzelas.Server.Service.Catalogo;

public class CatalogoService (ICatalogoRepository repository): ICatalogoService
{
    private readonly ICatalogoRepository _repository = repository;
    

    public async Task<IEnumerable<CatalogoDTO>?> ListarCatalogos()
    {
        var response = await _repository.ListarCatalogos();

        return response.Select(x => new CatalogoDTO()
        {
            CatalogoId = x.Id,
            CatalogoTitulo = x.Titulo,
            CatalogoImagem = $"{URL.Server.URL}/catalogos/{x.Id}/{x.Imagem}",
            CatalogoData = x.Data,
            CatalogoDescricao = x.Descricao

        });
    }
    public async Task<IEnumerable<CatalogoDTO>?> PesquisarCatalogos(string busca)
    {
        if(string.IsNullOrEmpty(busca)) return null;
        var response = await _repository.PesquisarCatalogos(busca);

        return response.Select(x => new CatalogoDTO()
        {
            CatalogoId = x.Id,
            CatalogoTitulo = x.Titulo,
            CatalogoImagem = $"{URL.Server.URL}/catalogos/{x.Id}/{x.Imagem}",
            CatalogoData = x.Data,
            CatalogoDescricao = x.Descricao

        });
    }

    public async Task<CatalogoDTO?> VisualizarCatalogo(CatalogoDTO catalogo)
    {
        var response = await _repository.VisualizarCatalogo(new CatalogoModel(){ Id = catalogo.CatalogoId});
        if (response is null) return null;

        return  new CatalogoDTO()
        {
            CatalogoId = response.Id,
            CatalogoTitulo = response.Titulo,
            CatalogoImagem = $"{URL.Server.URL}/catalogos/{response.Id}/{response.Imagem}",
            CatalogoData = response.Data,
            CatalogoDescricao = response.Descricao

        };

    }

    
}
