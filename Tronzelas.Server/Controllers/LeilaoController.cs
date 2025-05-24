using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model.Hubs;
using Tronzelas.Server.Service.Leilao;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeilaoController(IHubContext<LeilaoHub> lance, ILeilaoService service) : ControllerBase
    {
        private readonly ILeilaoService _service = service;
        private readonly IHubContext<LeilaoHub> _lance = lance;

        [HttpGet, Route("/listar/leiloes/lote/{loteid}")]
        public async Task<IActionResult> ListarLeiloes(int loteid)
        {
            LoteDTO lote = new LoteDTO { LoteId = loteid };
            if (lote == null) return BadRequest("Erro: Informe o id do lote");
            var response = await _service.ListarLeiloes(loteid);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

        [HttpGet, Route("/visualizar/leilao/{leilaoid}")]
        public async Task<IActionResult> VisualizarLeilao(int leilaoid)
        {
            LeilaoDTO leilao = new LeilaoDTO{LeilaoId = leilaoid};
            if(leilao == null) return BadRequest("Erro: Informe o Id do leilao");
            var response = await _service.VisualizarLeilao(leilao);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

        [HttpGet, Route("/visualizar/leilao/lote/{loteid}")]
        public async Task<IActionResult> VisualizarLeilaoPorLote(int loteid)
        {
            LeilaoDTO leilao = new LeilaoDTO{LeilaoLoteFk = loteid};
            if(leilao == null) return BadRequest("Erro: Informe o Id do leilao");
            var response = await _service.VisualizarLeilao(leilao);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

        [HttpPost, Route("/entrar/leilao")]
        public Task<IActionResult> EntrarLeilao(int leilaoId, int clienteId)
        {

            var mensagem = $"Cliente {clienteId} entrou no leilão {leilaoId}";
            var response =  _lance.Clients.Group(leilaoId.ToString()).SendAsync("ReceberNotificacao", mensagem);
            return Task.FromResult<IActionResult>(response is not null ? StatusCode(200, "Sucesso: Entraste no Leilão com sucesso")
            : StatusCode(404, "Erro: Não foi possível entrar no leilão"));
        }

        [HttpPost, Route("/sair/leilao")]
        public Task<IActionResult> SairLeilao(int leilaoId, int clienteId)
        {

            var mensagem = $"Cliente {clienteId} saiu do leilão {leilaoId}";
            var response =  _lance.Clients.Group(leilaoId.ToString()).SendAsync("ReceberNotificacao", mensagem);
            return Task.FromResult<IActionResult>(response is not null ? StatusCode(200, "Sucesso: Saíste do Leilão com sucesso")
            : StatusCode(404, "Erro: Não foi possível sair do leilão"));
        }
    
    }
}
