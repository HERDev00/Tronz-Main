using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Lote;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoteController(ILoteService service) : ControllerBase
    {
        private readonly ILoteService _service = service;
        [HttpPost, Route("/submeter/lote")]
        public async Task<IActionResult> SubmeterLote()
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
                var produto = new StoqueResponseDTO()
                {
                    Loteres =
                    {
                        LoteMarca = form["Marca"]!,
                        LoteModelo = form["Modelo"]!,
                        LoteFabricante = form["Fabricante"]!,
                        LoteMudancas = form["Mudancas"]!,
                        LoteMatricula = form["Matricula"]!,
                        LoteCor = form["Cor"]!,
                        LoteNotas = form["Notas"]!,
                        LotePrecobase = double.Parse(form["Precobase"]!),
                        LoteTipodecarro = form["Tipodecarro"]!,
                        LoteTipodemotor = form["Tipodemotor"]!,
                        LoteEstadodoveiculo = form["Estadodoveiculo"]!,
                        LoteCatalogoFk = int.Parse(form["CatalogoFk"]!),
                        LoteVendedorFk = int.Parse(form["VendedorFk"]!),
                        LoteStatus = form["Status"]! == "true",

                    },
                    Files =  form.Files.ToList()
                };
                var response = await _service.SubmeterLote(produto);
                return response.Contains("sucesso", StringComparison.CurrentCultureIgnoreCase) ?
                    StatusCode(201, response) :
                    BadRequest(response);
                }
                catch(System.Exception ex)
                {
                    return StatusCode(500, $"Ocorreu um erro interno ao processar a solicitação:\n{ex}");
                }
        }
       
        [HttpGet, Route("/listar/lotes")]
        public async Task<IActionResult> ListarLotes()
        {
           var response = await _service.ListarLotes();
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
        [HttpGet, Route("/listar/lotes/catalogo/{id}")]
        public async Task<IActionResult> ListarLotesCatalogo(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o catalogo do lote");
            var list = await _service.ListarLotes();
            var response = list.Where(l => l.LoteCatalogoFk == id);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }
        [HttpGet, Route("/listar/lotes/vendedor/{id}")]
        public async Task<IActionResult> ListarLotesVendedor(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o catalogo do lote");
            var list = await _service.ListarLotes();
            var response = list.Where(l => l.LoteVendedorFk == id);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

         [HttpGet, Route("/Buscar/lote/{id}")]
        public async Task<IActionResult> BuscarLote(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe os dados do lote");
            LoteDTO lote = new()
            {
                LoteId = id
            };
            var response = await _service.BuscarLote(lote);
            return response is not null ? StatusCode(200, response) : StatusCode(404, response);
        }

       

    }
}
