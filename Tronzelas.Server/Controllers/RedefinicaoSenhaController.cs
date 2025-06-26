using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.RedefinicaoSenha;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RedefinicaoSenhaController(IRedefinicaoSenhaService redefinicaoSenhaService) : ControllerBase
    {
        private readonly IRedefinicaoSenhaService _redefinicaoSenhaService = redefinicaoSenhaService;

        [HttpPost("/guardar/codigo")]
        public async Task<IActionResult> GuardarCodigo([FromBody] int clienteFk)
        {
            if (clienteFk <= 0) return BadRequest("Erro: Cliente inválido.");
            var result = await _redefinicaoSenhaService.GuardarCodigo(clienteFk);
            return result.Contains("Sucesso") ? StatusCode(201, result) : StatusCode(500, result);
        }

        [HttpGet("/verificar/codigo/{clienteFk}/{codigo}")]
        public async Task<IActionResult> VerificarCodigo( int clienteFk, string codigo)
        {
            if (clienteFk <= 0 || string.IsNullOrEmpty(codigo)) 
                return BadRequest("Erro: Cliente inválido ou código vazio.");
            var redefinicaoSenha = new RedefinicaoSenhaDTO
            {
                RedefinicaoClienteFk = clienteFk,
                RedefinicaoCodigoHash = codigo
            };
            var result = await _redefinicaoSenhaService.VerificarCodigo(redefinicaoSenha);
            return result.Contains("Sucesso") ? StatusCode(201, result) : StatusCode(500, result);
        }

        [HttpDelete("/limpar/codigos")]
        public async Task<IActionResult> LimparCodigos()
        {
            var result = await _redefinicaoSenhaService.LimparCodigos();
            return Ok(result);
        }
    }
}
