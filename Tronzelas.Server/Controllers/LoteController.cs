using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Lote;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoteController(ILoteService service) : ControllerBase
    {
        private readonly ILoteService _service = service;
       
        [HttpGet, Route("/visualizar/lotes")]
        public async Task<IActionResult> ListarLotes()
        {
           var response = await _service.ListarLotes();
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

        [HttpGet, Route("/Buscar/lote/{id}")]
        public async Task<IActionResult> BuscarLote(LoteDTO lote)
        {
            if(lote == null) return BadRequest("Erro: Informe os dados do lote");
            var response = await _service.BuscarLote(lote);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

        [HttpGet, Route("/listar/lotes/{vendedorFk}")]
        public async Task<IActionResult> ListarLotesPorVendedor(int vendedorFk)
        {
            if(vendedorFk < 1) return BadRequest("Erro: Informe o vendedor");
            var response = await _service.ListarLotesPorVendedor(vendedorFk);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
    }
}
