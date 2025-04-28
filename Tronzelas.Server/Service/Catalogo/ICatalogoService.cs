using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Catalogo;

public interface ICatalogoService
{
    Task<IEnumerable<CatalogoDTO>?> ListarCatalogos();
    Task<CatalogoDTO?> VisualizarCatalogo(CatalogoDTO catalogo);
}
