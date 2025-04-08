using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Pagamento;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagamentoController(IPagamentoService service) : ControllerBase
    {
        private readonly IPagamentoService _service = service;

        [HttpPost, Route("/guardar/comprovativo")]
        public async Task<IActionResult> GuardarComprovativo([ FromForm] PagamentoDTO pagamentos)
        {
            try
            {
                // Verificar se a requisição possui conteúdo multimídia
                /*if (!Request.HasFormContentType)
                {
                    return BadRequest("O conteúdo deve ser enviado como multipart/form-data");
                }

                var form = await Request.ReadFormAsync();

                // Mapear os dados do formulário para o DTO
                var pagamento = new PagamentoDTO
                {
                    PagamentoComprovativoFile = form.Files.GetFile("Comprovativo"),
                    PagamentoComprovativo = form["Comprovativo"]!,
                    PagamentoFkcliente = int.Parse(form["Fkcliente"]!),
                    PagamentoFkleilao = int.Parse(form["Fkleilao"]!)
                };*/
                
                var response = await _service.GuardarComprovativo(pagamentos);
                if (response.Contains("Sucesso")) return StatusCode(201, response);
                return StatusCode(500, response);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            
        }

        [HttpGet, Route("/buscar/comprovativo/{id}")]
        public async Task<IActionResult> BuscarComprovativo(int id)
        {
            var pagamento = new PagamentoDTO{ PagamentoId = id};
            var response = await _service.BuscarComprovativo(pagamento);
            if (response is null) return NotFound("Comprovativo não encontrado.");
            return Ok(response);
        }

        [HttpDelete, Route("/eliminar/comprovativo")]
        public async Task<IActionResult> EliminarComprovativo(int id)
        {
            var pagamento = new PagamentoDTO{ PagamentoId = id};
            var response = await _service.EliminarComprovativo(pagamento);
            if (response is null) return NotFound("Comprovativo não encontrado.");
            return Ok(response);
        }

        [HttpGet, Route("/listar/comprovativos")]
        public async Task<IActionResult> ListarComprovativos()
        {
            var response = await _service.ListarComprovativos();
            if (response is null) return NotFound("Comprovativo não encontrado.");
            return Ok(response);
        }

        
    }
}
