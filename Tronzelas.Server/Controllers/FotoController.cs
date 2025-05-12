using System.Net.Mime;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Foto;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FotoController ( IFotoService service): ControllerBase
    {
        private readonly IFotoService _service = service;

        [HttpPost, Route("/carregar/imagem")]
        public async Task<IActionResult> CarregarImagem()
        {
            try
            {
                // Verificar se a requisição possui conteúdo multimídia
                if (!Request.HasFormContentType)
                {
                    return BadRequest("O conteúdo deve ser enviado como multipart/form-data");
                }

                var form = await Request.ReadFormAsync();

                // Mapear os dados do formulário para o DTO
                var fot = new FotoDTO
                {
                    // Dados pessoais
                    FotoLoteFk = int.Parse(form["FotoLoteFk"]!),
                    FotoPath = form["FotoPath"]!,
                    FotoImagem = form.Files.GetFile("FotoImagem"),
                };

                // Chamar o serviço para processar o cadastro
                var response = await _service.CarregarImagem(fot);
                if (response.Contains ("Sucesso")) return Ok(response);
                return Ok(null);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Ocorreu um erro interno ao processar a solicitação:\n{ex}");
            }
        }

        [HttpGet, Route("/listar/imagens/{LoteFk}")]
        public async Task<IActionResult> ListarImagens(int LoteFk)
        {
            if (LoteFk == 0) return BadRequest("Erro: Informe o id do leilão");
            var response = await _service.ListarImagens(LoteFk);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }


        [HttpDelete, Route("/excluir/imagem/{id}")]
        public async Task<IActionResult> EliminarImagem(FotoDTO foto)
        {
            if(foto == null) return BadRequest("Erro: Informe os dados da imagem");
            var response = await _service.EliminarImagem(foto);
            return response.Contains("Sucesso") ? StatusCode(200, response) : StatusCode(404, response);

        }
    
    }
}
