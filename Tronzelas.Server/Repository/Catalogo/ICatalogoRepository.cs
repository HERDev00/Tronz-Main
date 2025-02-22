using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Catalogo;

public interface ICatalogoRepository
{
    Task<IEnumerable<CatalogoModel>> ListarCatalogos();
    Task<CatalogoModel?> VisualizarCatalogo(CatalogoModel catalogo);
}
