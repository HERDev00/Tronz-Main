using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Notificacao;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacaoController : ControllerBase
    {
        private readonly INotificacaoService _notificacao;
        public NotificacaoController(INotificacaoService notificacao)
        {
            _notificacao = notificacao;
        }

        [HttpGet, Route("/listar/notificacoes")]
        public async Task<IActionResult> ListarNotificacoes()
        {
            return StatusCode(200, await _notificacao.ListarNotificacoes());
        }

        [HttpPost, Route("/notificar/usuario")]
        public async Task<IActionResult> NotificarUsuario(NotificacaoDTO notificacao)
        {
            if (notificacao is null) return BadRequest("Erro: Informe os dados da notificação!");
            var response = await _notificacao.NotificarUsuario(notificacao);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
    }
}
