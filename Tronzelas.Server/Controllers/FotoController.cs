using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Foto;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FotoController : ControllerBase
    {
        private readonly IFotoService _service;
        public FotoController( IFotoService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("carregar/imagem/")]
        public async Task<IActionResult> CarregarImagem(FotoDTO foto)
        {
            if (foto == null) return BadRequest("Erro: Informe os dados deste imagem");
            var response = await _service.CarregarImagem(foto);
            if (response.Contains ("Sucesso")) return Ok(response);
            return Ok(null);
        }

        [HttpGet]
        [Route("listar/imagens/{LoteFk}")]
         public async Task<IActionResult> ListarImagens(int LoteFk)
        {
            if (LoteFk == 0) return BadRequest("Erro: Informe o id do leilão");
            var response = await _service.ListarImagens(LoteFk);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }


        [HttpDelete]
        [Route("excluir/lance/{id}")]
        public async Task<IActionResult> EliminarImagem(int id)
        {
            if (id == 0) return BadRequest("Erro: Informe o id do imagem");
            var response = await _service.EliminarImagem(id);
            return response.Contains("Sucesso") ? StatusCode(200, response) : StatusCode(404, response);

        }
    
    }
}
