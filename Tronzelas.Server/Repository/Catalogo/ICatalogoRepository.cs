using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Catalogo;

public interface ICatalogoRepository
{
    Task<IEnumerable<CatalogoModel>> ListarCatalogos();
    Task<IEnumerable<CatalogoModel>> PesquisarCatalogos(string busca);
    Task<CatalogoModel?> VisualizarCatalogo(CatalogoModel catalogo);
}
