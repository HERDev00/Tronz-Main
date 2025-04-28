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
       
        [HttpGet, Route("/listar/lotes")]
        public async Task<IActionResult> ListarLotes()
        {
           var response = await _service.ListarLotes();
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

         [HttpGet, Route("/Buscar/lote/{id}")]
        public async Task<IActionResult> BuscarLote(int id)
        {
            if(id == null) return BadRequest("Erro: Informe os dados do lote");
            LoteDTO lote = new()
            {
                LoteId = id
            };
            var response = await _service.BuscarLote(lote);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

       

    }
}
