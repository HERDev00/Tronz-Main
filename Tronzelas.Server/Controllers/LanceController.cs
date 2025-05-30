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


        [HttpGet, Route("/listar/lances")]
        public async Task<IActionResult> ListarLances()
        {
            var response = await service.ListarLances();
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
        [HttpGet, Route("/listar/lances/leilao/{id}")]
        public async Task<IActionResult> ListarLancesLeilao(int id)
        {
            var response = await service.ListarLancesLeilao(id);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
        [HttpGet, Route("/listar/lances/cliente/{id}")]
        public async Task<IActionResult> ListarLancesCliente(int id)
        {
            var response = await service.ListarLancesCliente(id);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

    
    
    }
}
