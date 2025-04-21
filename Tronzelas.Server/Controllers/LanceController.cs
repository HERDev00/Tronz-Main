using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Lance;
using Tronzelas.Server.Model.Hubs;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanceController(IHubContext<LeilaoHub> lance, ILanceService service) : ControllerBase
    {

        private readonly ILanceService service = service;
        private readonly IHubContext<LeilaoHub> _lance = lance;

        [HttpPost, Route("/fazer/lance")]
        public async Task<IActionResult> FazerLance(LanceDTO lance)
        {
            if (lance == null) return BadRequest("Erro: Informe os dados deste lance");
            var response = await service.FazerLance(lance);
            if (response.Contains("sucesso"))
            {
                var mensagem = $"{lance.Cliente.ClienteNome}: {lance.LanceValor} Kzs";
                await _lance.Clients.Group(lance.Leilao.LeilaoId.ToString()).SendAsync("DarLance", mensagem);
                return Ok(response);   
            }
            return BadRequest(response);
        }

        
        [HttpGet, Route("/listar/lances/leilao/{idLeilao}")]
        public async Task<IActionResult> ListarLances(int idLeilao)
        {
            if(idLeilao < 1) return BadRequest("Erro: Informe os dados do lance");
            var response = await service.ListarLances(idLeilao);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

        [HttpGet, Route("/listar/lances/cliente/{idCliente}")]
        public async Task<IActionResult> ListarLancesPorCliente(int idCliente)
        {
            if(idCliente < 1) return BadRequest("Erro: Informe os dados do lance");
            var response = await service.ListarLances(idCliente);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
    
    }
}
