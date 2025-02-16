using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Funcionario;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioController (IFuncionarioService service): ControllerBase
    {
        private readonly IFuncionarioService _service = service;


        //private readonly StoragePath = "C:/Users/Ruben HR/Imagens/StorageTronzelasMain";
        private readonly string storage = "C:/Users/THE XABABA/Pictures/StorageTronzelas/";

        [HttpPost, Route("cadastrar/funcionario")]
        public async Task<IActionResult> CadastrarFuncionario(FuncionarioDTO funcionario)
        {
            if(funcionario is null) return BadRequest("Erro: Informe os dados do funcionario!");
            var resp = await _service.CadastrarFuncionario(funcionario);
            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }


        [HttpGet, Route("listar/funcionario")]
        public async Task<IActionResult> ListarFuncionario()
        {

            var resp = await _service.ListarFuncionario();

           return resp is not null? StatusCode(200, resp): StatusCode(404, resp);

        }

        [HttpDelete, Route("eliminar/funcionario")]
        public async Task<IActionResult> EliminarFuncionario(int id)
        {
            if(id < 1) return BadRequest("Erro: Digite o id do funcionario que deseja eliminar!");

            var resp = await _service.EliminarFuncionario(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
            
        }

        
        [HttpPut, Route("banir/usuario")]
        public async Task<IActionResult> BanirUsuario(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do usuário!");
             
            var resp = await _service.BanirUsuario(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        [HttpPut, Route("iniciar/leilao")]
        public async Task<IActionResult> IniciarLeilao(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do leilão");

            var resp = await _service.IniciarLeilao(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        [HttpPut, Route("fechar/leilao")]
        public async Task<IActionResult> FecharLeilao(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do leilão!");

            var resp = await _service.FecharLeilao(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        [HttpPost, Route("cadastrar/lote")]
        public async Task<IActionResult> CadastrarLote([FromForm] StoqueResponseDTO lote)
        {
            if (lote == null) return BadRequest("Erro: Informe os dados do lote");
            if (lote.Files == null) return BadRequest("Erro: Selecione as imagens do lote");

            string fullpath = Path.Combine(storage, "Lotes");

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }
            var lista = new List<string>();

            foreach (var item in lote.Files)
            {
                string caminhoArquivo = Path.Combine(fullpath, item.FileName);
                lista.Add(item.Name);
                await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
                await item.CopyToAsync(stream);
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
                LoteCatalogoFk = lote.Loteres.LoteCatalogoFk,
                LoteVendedorFk = lote.Loteres.LoteVendedorFk,
                Fotos = lista.Select(x => new FotoDTO
                {
                    FotoPath = x,
                })
            };
            var response = await _service.CadastrarLote(produto);
            return Ok(response);
        }

        [HttpPut, Route("editar/lote")]
        public async Task<IActionResult> EditarLote([FromForm] StoqueResponseDTO lote)
        {
            if (lote == null) return BadRequest("Erro: Informe os dados do lote");
            if (lote.Files == null) return BadRequest("Erro: Selecione as imagens do lote");

            string fullpath = Path.Combine(storage, "Lotes");

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }
            var lista = new List<string>();

            foreach (var item in lote.Files)
            {
                string caminhoArquivo = Path.Combine(fullpath, item.FileName);
                lista.Add(item.Name);
                await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
                await item.CopyToAsync(stream);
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
                LoteCatalogoFk = lote.Loteres.LoteCatalogoFk,
                LoteVendedorFk = lote.Loteres.LoteVendedorFk,
                Fotos = lista.Select(x => new FotoDTO
                {
                    FotoPath = x,
                })
            };;

            var resp = await _service.EditarLote(produto);

           return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        [HttpDelete, Route("excluir/lote")]
        public async Task<IActionResult> ExcluirLote(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do lote");

            var resp = await _service.ExcluirLote(id);

           return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        [HttpPost, Route("criar/catalogo")]
        public async Task<IActionResult> CriarCatalogo(CatalogoDTO catalogo)
        {
            if(catalogo is null) return BadRequest("Erro: Informe os dados do catalogo");

            var resp = await _service.CriarCatalogo(catalogo);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);

        }

        
        [HttpPut, Route("editar/catalogo")]
        public async Task<IActionResult> EditarCatalogo(CatalogoDTO catalogo)
        {
            if(catalogo is null) return BadRequest("Erro: Informe os dados do catalogo");

            var resp = await _service.EditarCatalogo(catalogo);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }


        
        [HttpDelete, Route("remover/catalogo")]
        public async Task<IActionResult> RemoverCatalogo(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do catalogo");

            var resp = await _service.RemoverCatalogo(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        [HttpPut, Route("desbanir/usuario")]
        public async Task<IActionResult> DesbanirUsuario(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do usuário!");
             
            var resp = await _service.DesbanirUsuario(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        [HttpPost, Route("criar/leilao")]
        public async Task<IActionResult> CriarLeilao(LeilaoDTO leilao)
        {
            if(leilao is null) return BadRequest("Erro: Informe os dados do leilão");

            var resp = await _service.CriarLeilao(leilao);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp); 

        }

        
        [HttpPut, Route("editar/leilao")]
        public async Task<IActionResult> EditarLeilao(LeilaoDTO leilao)
        {
            if(leilao is null) return BadRequest("Erro: Informe os dados do leilão");

            var resp = await _service.EditarLeilao(leilao);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        [HttpDelete, Route("excluir/leilao")]
        public async Task<IActionResult> ExcluirLeilao(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do leilão");

            var resp = await _service.ExcluirLeilao(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        

    }

}
