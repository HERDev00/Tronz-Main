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

        [HttpPost, Route("/Cadastrar/lote")]
        public async Task<IActionResult> CadastrarLote([FromForm] LoteDTO lote)
        {
            return Ok();
        }

        [HttpGet, Route("/visualizar/lotes")]
        public async Task<IActionResult> ListarLotes()
        {
            return Ok();
        }
    }
}
