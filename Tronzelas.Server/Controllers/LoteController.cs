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

        [HttpGet, Route("Buscar/lote/{id}")]
        public async Task<IActionResult> BuscarLote(int id)
        {
            if (id == 0) return BadRequest("Erro: Informe o id do lote");
            var response = await _service.BuscarLote(id);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
    }
}
