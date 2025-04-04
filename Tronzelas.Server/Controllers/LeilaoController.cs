using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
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

        [HttpGet, Route("/listar/leiloes")]
        public async Task<IActionResult> ListarLeiloes()
        {
            var response = await _service.ListarLeiloes();
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

        [HttpGet, Route("/visualizar/leilao/{id}")]
        public async Task<IActionResult> VisualizarLeilao(int leilaoid)
        {
            LeilaoDTO leilao = new LeilaoDTO{LeilaoId = leilaoid};
            if(leilao == null) return BadRequest("Erro: Informe o Id do leilao");
            var response = await _service.VisualizarLeilao(leilao);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
    
    }
}
