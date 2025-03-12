using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Lance;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanceController : ControllerBase
    {

        private readonly ILanceService _service;
        public LanceController( ILanceService service)
        {
            _service = service;
        }

        [HttpPost, Route("/fazer/lance/")]
        public async Task<IActionResult> FazerLance(LanceDTO lance)
        {
            if (lance == null) return BadRequest("Erro: Informe os dados deste lance");
            var response = await _service.FazerLance(lance);
            if (response.Contains ("Sucesso")) return Ok(response);
            return Ok(null);
        }

        
        [HttpGet, Route("/listar/lances/{idCliente}")]
        public async Task<IActionResult> ListarLances(LanceDTO lance)
        {
            if(lance == null) return BadRequest("Erro: Informe os dados do lance");
            var response = await _service.ListarLances(lance);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
    
    }
}
