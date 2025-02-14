using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Server.Service.Leilao;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeilaoController : ControllerBase
    {
        private readonly ILeilaoService _service;
        public LeilaoController( ILeilaoService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("listar/leiloes")]
        public async Task<IActionResult> ListarLeiloes()
        {
            var response = await _service.ListarLeiloes();
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

        [HttpGet]
        [Route("visualizar/leilao/{id}")]
        public async Task<IActionResult> VisualizarLeilao(int id)
        {
            if (id == 0) return BadRequest("Erro: Informe o id do leilão");
            var response = await _service.VisualizarLeilao(id);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
    
    }
}
