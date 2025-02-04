using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Funcionario;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioController(IFuncionarioService service) : ControllerBase
    {
        private readonly IFuncionarioService _service = service;

        //private readonly StoragePath = "C:/Users/Ruben HR/Imagens/StorageTronzelasMain";

        [HttpPost, Route("/cadastrar/funcionario")]
        public async Task<IActionResult> CadastrarFuncionario([FromForm] FuncionarioDTO funcionario)
        {
            /*if(funcionario == null) return BadRequest("Erro: Informe os dados do funcionário");
            if(funcionario.Files == null) return BadRequest("Selecione a imagem do funcionário");

            string fullpath = Path.Combine(StoragePath, "Funcionario-avatar");*/

            return Ok();

        }

        private readonly string storage = "C:/Users/Ruben HR/Imagens/StorageTronzelasMain";

         [HttpPost, Route("/Cadastrar/lote")]
        public async Task<IActionResult> CadastrarLote([FromForm] StoqueResponseDTO lote)
        {
            if(lote == null) return BadRequest("Erro: Informe os dados do lote");
            if(lote.Files == null) return BadRequest("Erro: Selecione as imagens do lote");

            string fullpath = Path.Combine(storage, "Lotes");

            if(Directory.Exists(fullpath))
            {
                Directory.CreateDirectory((fullpath));
            } 
            var lista = new List<string>();
            
            foreach(var item in lote.Files)
            {
                string caminhoArquivo = Path.Combine(fullpath, item.FileName);
                lista.Add(item.Name);
                using (var stream = new FileStream(caminhoArquivo, FileMode.Create)) 
                {
                    await item.CopyToAsync(stream);
                }

            }

            var produto = new LoteDTO()
            {
                LoteModelo = lote.Loteres.LoteModelo,
                LoteFabricante = lote.Loteres.LoteFabricante,
                LoteMudancas = lote.Loteres.LoteMudancas,
                LoteNumerodocarro = lote.Loteres.LoteNumerodocarro,
                LoteCor = lote.Loteres.LoteCor,
                LoteNotas = lote.Loteres.LoteNotas,
                LoteTipodecarro = lote.Loteres.LoteTipodecarro,
                LoteTipodemotor = lote.Loteres.LoteTipodemotor,
                LoteEstadodoveiculo = lote.Loteres.LoteEstadodoveiculo,
                Fotos = lista.Select(x => new FotoDTO
                {
                    FotoPath = x,
                })
            };
            var response = await _service.CadastrarLote(produto);
            return Ok(response);
        }
    }
}
