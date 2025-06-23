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
            
           if(resp is null) return BadRequest();
          // if(resp.Sucesso) return Ok(resp.Mensagem);

                
            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        [HttpGet, Route("/logar/conta/funcionario/{email}/{senha}")]
        public async Task<IActionResult> LogarContaFuncionario(string email, string senha)
        {
            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha)) 
                return BadRequest("Erro: Informe o email e senha do funcionario!");

            var funcionario = new FuncionarioDTO
            {
                FuncionarioEmail = email,
                FuncionarioSenha = senha
            };
        
            var response = await _service.LogarContaFuncionario(funcionario);
            return response is not null ? StatusCode(200, response) 
            : StatusCode(400, "As credenciais estão incorretas ou não existem.");
        }


        [HttpGet, Route("/listar/funcionario")]
        public async Task<IActionResult> ListarFuncionario()
        {

            var resp = await _service.ListarFuncionario();

           return resp is not null? StatusCode(200, resp): StatusCode(404, resp);

        }

        [HttpDelete, Route("/eliminar/funcionario/{id}")]
        public async Task<IActionResult> EliminarFuncionario(int id)
        {
            if(id < 1) return BadRequest("Erro: Digite o id do funcionario que deseja eliminar!");

            var resp = await _service.EliminarFuncionario(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
            
        }

        [HttpPut, Route("/banir/usuario/{id}")]
        public async Task<IActionResult> BanirUsuario(int id)
        {
            if(id < 1) return BadRequest("Erro: Digite o id do cliente que deseja banir!");

            var resp = await _service.BanirUsuario(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
            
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
                        LoteCatalogoFk = 1, // Substitua por um valor válido ou remova se não for necessário
                        LoteVendedorFk = 1, // Substitua por um valor válido ou remova se não for necessário
                        LoteStatus = form["Status"]! == "true",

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
        public async Task<IActionResult> EditarLote(LoteDTOResponse lote)
        {
            if (lote == null) return BadRequest("Erro: Informe os dados do lote");
            if (lote.LoteId < 1) return BadRequest("Erro: Selecione o lote que deseja editar!");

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
        public async Task<IActionResult> EditarCatalogo()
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
                    CatalogoId = int.Parse(form["Id"]!),
                    CatalogoTitulo = form["Titulo"]!,
                    CatalogoData = DateTime.Parse(form["Data"]!).ToUniversalTime(),
                    CatalogoDescricao = form["Descricao"]!,
                    CatalogoStatus = form["Status"]!,
                    Imagem = form.Files.GetFile("Imagem"),
                };
               
                // Chamar o serviço para processar o cadastro
                var resp = await _service.EditarCatalogo(catalogo);
                if (resp.Contains("Sucesso")) return StatusCode(201, resp);
            return StatusCode(500, resp);

            }
            catch(System.Exception ex)
            {
                return StatusCode(500, $"Ocorreu um erro interno ao processar a solicitação:\n{ex}");
            }

            //if (catalogo is null) return BadRequest("Erro: Informe os dados do catalogo");

            

            //return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }


        
        [HttpDelete, Route("/remover/catalogo")]
        public async Task<IActionResult> RemoverCatalogo(int id)
        {
            if(id < 1) return BadRequest("Erro: Informe o id do catalogo");

            var resp = await _service.RemoverCatalogo(id);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }

        


        
        [HttpPost, Route("/criar/leilao/{idlote}")]
        public async Task<IActionResult> CriarLeilao(int idlote)
        {
            if(idlote < 1) return BadRequest("Erro: Informe o id do lote");

            var resp = await _service.CriarLeilao(idlote);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp); 

        }
        [HttpPost, Route("/iniciar/leilao/{idcatalogo}")]
        public async Task<IActionResult> IniciarLeilao(int idcatalogo)
        {
            if(idcatalogo < 1) return BadRequest("Erro: Informe o id do catalogo");

            var resp = await _service.IniciarLeilao(idcatalogo);

            return resp.Contains("Sucesso")? StatusCode(200, resp): StatusCode(404, resp);
        }
        [HttpPost, Route("/fechar/leilao/{idcatalogo}")]
        public async Task<IActionResult> FecharLeilao(int idcatalogo)
        {
            if(idcatalogo < 1) return BadRequest("Erro: Informe o id do catalogo");

            var resp = await _service.FecharLeilao(idcatalogo);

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


        [HttpGet, Route("/buscar/funcionario/{id}")]
        public async Task<IActionResult> BuscarFuncionario(int id)
        { 
            var response = await _service.BuscarFuncionario(new FuncionarioDTO{FuncionarioId = id});
            return response is not null ? StatusCode(200, response) : 
            StatusCode(400, "Funcionario não encontrado");
        } 


    }

}
