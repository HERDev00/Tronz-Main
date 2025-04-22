using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Catalogo;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogoController (ICatalogoService catalogo) : ControllerBase
    {
        private readonly ICatalogoService _catalogo = catalogo;
      
       
        [HttpGet, Route("/listar/catalogos")]
        public async Task<IActionResult> ListarCatalogos()
        {
            var response = await _catalogo.ListarCatalogos();
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);

        }
        [HttpGet, Route("/pesquisar/catalogos/{busca}")]
        public async Task<IActionResult> PesquisarCatalogos(string busca)
        {
            var response = await _catalogo.PesquisarCatalogos(busca);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);

        }
        
        [HttpGet ,Route("/visualizar/catalogo/{catalogoId}")]
        public async Task<IActionResult> VisualizarCatalogo(int catalogoId)
        {
            CatalogoDTO catalogo = new CatalogoDTO{CatalogoId = catalogoId};
            var response = await _catalogo.VisualizarCatalogo(catalogo);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);

        }
    }
}
