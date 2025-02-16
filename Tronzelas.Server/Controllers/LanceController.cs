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

        [HttpPost]
        [Route("fazer/lance/")]
        public async Task<IActionResult> FazerLance(LanceDTO lance)
        {
            if (lance == null) return BadRequest("Erro: Informe os dados deste lance");
            var response = await _service.FazerLance(lance);
            if (response.Contains ("Sucesso")) return Ok(response);
            return Ok(null);
        }
         [HttpPut]
        [Route("ajustar/lance/")]
         public async Task<IActionResult> AjustarLance(LanceDTO lance)
        {
            if (lance == null) return BadRequest("Erro: Informe os dados deste lance");
            var response = await _service.AjustarLance(lance);
            return response.Contains("Sucesso") ? StatusCode(200, response) : StatusCode(404, response);
        }

        
        
        [HttpDelete]
        [Route("excluir/lance/{id}")]
        public async Task<IActionResult> ExcluirLance(int id)
        {
            if (id == 0) return BadRequest("Erro: Informe o id do lance");
            var response = await _service.ExcluirLance(id);
            return response.Contains("Sucesso") ? StatusCode(200, response) : StatusCode(404, response);

        }

        [HttpGet]
        [Route("listar/lances/{idCliente}")]
        public async Task<IActionResult> ListarLances(int idCliente)
        {
            return StatusCode(200, await _service.ListarLances(idCliente));
        }
    
    }
}
