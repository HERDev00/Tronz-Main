using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Funcionario;
using Tronzelas.Server.URL;
using Microsoft.AspNetCore.Http;
using Tronzelas.Server.Service.Sms;
using Tronzelas.Server.Model.Sms;
using Microsoft.AspNetCore.SignalR;
using Tronzelas.Server.Model.Hubs;


namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioController (IFuncionarioService service, ISMS isms, IHubContext<LeilaoHub> lance): ControllerBase
    {
        private readonly IFuncionarioService _service = service;
        private readonly IHubContext<LeilaoHub> _lance = lance;
        private readonly EnviarMensagem sms;
        private readonly string Storage = URL.Server.Storage;

        [HttpPost, Route("/cadastrar/funcionario")]
        public async Task<IActionResult> CadastrarFuncionario(FuncionarioDTO funcionario)
        {
            if(funcionario is null) return BadRequest("Erro: Informe os dados do funcionario!");
            var resp = await _service.CadastrarFuncionario(funcionario);
                

            
           // if(resp is null) return BadRequest();
          // if(resp.Sucesso) return Ok(resp.Mensagem);

                
            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        [HttpPost, Route("/logar/conta/funcionario")]
        public async Task<IActionResult> LogarContaFuncionario(FuncionarioDTO funcionario)
        {
            var response = await _service.LogarContaFuncionario(funcionario);
            if (response.Contains("Sucesso")) return StatusCode(201, response);
            return StatusCode(500, response);
        }


        [HttpGet, Route("/listar/funcionario")]
        public async Task<IActionResult> ListarFuncionario()
        {

            var resp = await _service.ListarFuncionario();

           return resp is not null? StatusCode(200, resp): StatusCode(404, resp);

        }

        [HttpDelete, Route("/eliminar/funcionario")]
        public async Task<IActionResult> EliminarFuncionario(int id)
        {
            if(id < 1) return BadRequest("Erro: Digite o id do funcionario que deseja eliminar!");

            var resp = await _service.EliminarFuncionario(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
            
        }

        
        [HttpPut, Route("/banir/usuario")]
        public async Task<IActionResult> BanirUsuario(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do usuário!");
             
            var resp = await _service.BanirUsuario(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        [HttpPut, Route("/iniciar/leilao")]
        public async Task<IActionResult> IniciarLeilao(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do leilão");

            var resp = await _service.IniciarLeilao(id);

            if(resp.Contains("Sucesso"))
            {
                var mensagem = $"Leilão iniciado com sucesso!";
                await _lance.Clients.Group(id.ToString()).SendAsync("ReceberNotificacao", mensagem);
                return StatusCode(200, resp);
            } 
            return StatusCode(404, resp);
        }

        [HttpPut, Route("/fechar/leilao")]
        public async Task<IActionResult> FecharLeilao(int idLeilao)
        {

            if(idLeilao < 1) return BadRequest("Erro: Informe o id do leilão!");

            var resp = await _service.FecharLeilao(idLeilao);

             if(resp.Contains("Sucesso"))
            {
                var lance = await _service.BuscarUltimoLance(idLeilao);
                if(lance is null) return BadRequest("Erro: Não foi possível encontrar o lance!");

                var mensagem = $"Leilão finalizado e {lance.Cliente.ClienteNome} ganhou o leilão com o valor de {lance.LanceValor} Kzs!";
                await _lance.Clients.Group(lance.Leilao.LeilaoId.ToString()).SendAsync("ReceberNotificacao", mensagem);
                await _lance.Clients.User(lance.Cliente.ClienteId.ToString()).SendAsync("ReceberNotificacao", mensagem);
                return StatusCode(200, resp);
            } 
            return StatusCode(404, resp);
        }

        [HttpPost, Route("/cadastrar/lote")]
        public async Task<IActionResult> CadastrarLote()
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
                    },
                    Files =  form.Files.ToList()
                };
                var response = await _service.CadastrarLote(produto);
                return response.Contains("sucesso", StringComparison.CurrentCultureIgnoreCase) ?
                    StatusCode(201, response) :
                    BadRequest(response);
                }
                catch(System.Exception ex)
                {
                    return StatusCode(500, $"Ocorreu um erro interno ao processar a solicitação:\n{ex}");
                }
        }

        [HttpPut, Route("/editar/lote")]
        public async Task<IActionResult> EditarLote(LoteDTO lote)
        {
            if (lote == null) return BadRequest("Erro: Informe os dados do lote");
            if (lote.LoteId < 1) return BadRequest("Erro: Selecione as imagens do lote");

            var resp = await _service.EditarLote(lote);

           return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        [HttpDelete, Route("/excluir/lote")]
        public async Task<IActionResult> ExcluirLote(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do lote");

            var resp = await _service.ExcluirLote(id);

           return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        [HttpPost, Route("/criar/catalogo")]
        public async Task<IActionResult> CriarCatalogo()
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
                var catalogo = new CatalogoDTO()
                {
                    CatalogoTitulo = form["Titulo"]!,
                    CatalogoData = DateTime.Parse(form["Data"]!).ToUniversalTime(),
                    CatalogoDescricao = form["Descricao"]!,
                    Imagem = form.Files.GetFile("Imagem"),
                };
               
                // Chamar o serviço para processar o cadastro
                var response = await _service.CriarCatalogo(catalogo);
                if (response.Contains("Sucesso")) return StatusCode(201, response);
            return StatusCode(500, response);

            }
            catch(System.Exception ex)
            {
                return StatusCode(500, $"Ocorreu um erro interno ao processar a solicitação:\n{ex}");
            }

        }

        
        [HttpPut, Route("/editar/catalogo")]
        public async Task<IActionResult> EditarCatalogo(CatalogoDTO catalogo)
        {
            if(catalogo is null) return BadRequest("Erro: Informe os dados do catalogo");

            var resp = await _service.EditarCatalogo(catalogo);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }


        
        [HttpDelete, Route("/remover/catalogo")]
        public async Task<IActionResult> RemoverCatalogo(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do catalogo");

            var resp = await _service.RemoverCatalogo(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        [HttpPut, Route("/desbanir/usuario")]
        public async Task<IActionResult> DesbanirUsuario(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do usuário!");
             
            var resp = await _service.DesbanirUsuario(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        [HttpPost, Route("/criar/leilao")]
        public async Task<IActionResult> CriarLeilao(LeilaoDTO leilao)
        {
            if(leilao is null) return BadRequest("Erro: Informe os dados do leilão");

            var resp = await _service.CriarLeilao(leilao);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp); 

        }

        
        [HttpPut, Route("/editar/leilao")]
        public async Task<IActionResult> EditarLeilao(LeilaoDTO leilao)
        {
            if(leilao is null) return BadRequest("Erro: Informe os dados do leilão");

            var resp = await _service.EditarLeilao(leilao);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        
        [HttpDelete, Route("/excluir/leilao")]
        public async Task<IActionResult> ExcluirLeilao(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do leilão");

            var resp = await _service.ExcluirLeilao(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }


        [HttpPost, Route("/buscar/funcionario")]
        public async Task<IActionResult> BuscarFuncionario(FuncionarioDTO funcionario)
        {
            var response = await _service.BuscarFuncionario(funcionario);
            return response is not null ? StatusCode(200, response) : 
            StatusCode(400, "Funcionario não encontrado");
        } 


    }

}
