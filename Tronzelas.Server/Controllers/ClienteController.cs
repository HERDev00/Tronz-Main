using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Sms;
using Tronzelas.Server.Service.Cliente;
using Tronzelas.Server.Service.RedefinicaoSenha;
using Tronzelas.Server.Service.Sms;
using Tronzelas.Server.URL;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController (IClienteService cliente, IRedefinicaoSenhaService redefinicaoSenha, ISMS isms): ControllerBase
    {
        private readonly IClienteService _cliente = cliente;
        private readonly IRedefinicaoSenhaService _redefinicaoSenha = redefinicaoSenha;
        private readonly ISMS _isms = isms;
        [HttpPost, Route("/criar/conta")]
        public async Task<IActionResult> CadastrarConta()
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
                var cliente = new ClienteCadastrarDTO
                {
                    // Dados pessoais
                    ClienteNome = form["Nome"]!,
                    ClienteEmail = form["Email"]!,
                    ClienteTelefone = form["Telefone"]!,
                    ClienteSenha = form["Senha"]!,
                    ClientePais = form["Pais"]!,
                    ClienteBI = form["BI"]!,
                    // Documentos anexados
                    Imgrosto = form.Files.GetFile("Rosto"),
                    Imgbifront = form.Files.GetFile("BilheteFrente"),
                    Imgbiback = form.Files.GetFile("BilheteVerso"),

                };

                // Chamar o serviço para processar o cadastro
                var response = await _cliente.CriarConta(cliente);
                if (response.Contains("Sucesso")) return StatusCode(201, response);
                return StatusCode(500, response);
            }
            catch(System.Exception ex)
            {
                return StatusCode(500, $"Ocorreu um erro interno ao processar a solicitação:\n{ex}");
            }
        }

        [HttpGet, Route("/logar/conta/{email}/{senha}")]
        public async Task<IActionResult> LogarConta(string email, string senha)
        {
            if (string.IsNullOrEmpty(email)) return BadRequest("Erro: Informe o seu email");
            if (string.IsNullOrEmpty(senha)) return BadRequest("Erro: Informe a sua senha");

            var cliente = new ClienteDTO
            {
                ClienteEmail = email,
                ClienteSenha = senha
            };
        
            var response = await _cliente.LogarConta(cliente);
            if (response is not null) return StatusCode(201, response);
            return StatusCode(500, "As credenciais estão incorretas ou não existem.");
        }

        [HttpPut, Route("/editar/perfil")]
        public async Task<IActionResult> EditarPerfil()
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
                var cliente = new ClienteDTO
                {
                    // Dados pessoais
                    ClienteId = int.Parse(form["Id"]!),
                    ClienteNome = form["Nome"]!,
                    ClienteEmail = form["Email"]!,
                    ClienteTelefone = form["Telefone"]!,
                    ClienteSenha = form["Senha"]!,
                    ClientePais = form["Pais"]!,
                    // Documentos anexados
                    Avatar = form.Files.GetFile("Avatar"),
                };
            
            var response = await _cliente.EditarPerfil(cliente);
           if (response.Contains("Sucesso")) return StatusCode(201, response);
                return StatusCode(500, response);
            }
            catch(System.Exception ex)
            {
                return StatusCode(500, $"Ocorreu um erro interno ao processar a solicitação:\n{ex}");
            }
        }

        [HttpGet, Route("/redefinir/senha/codigo/{busca}")]
        public async Task<IActionResult> RedefinirSenhaCodigo(string busca)
        {
            if (busca is null) return BadRequest("Erro: Informe o seu email ou seu telefone");
            var cliente = await _cliente.BuscarCliente(busca);
            if (cliente is null) return BadRequest("Erro: Não existe nenhum usuário com esse email");
            var response = await _redefinicaoSenha.GuardarCodigo(cliente.ClienteId);
            return response.Contains("Sucesso") ? StatusCode(200, cliente.ClienteId) : StatusCode(400);
        }
        [HttpPut, Route("/redefinir/senha/{busca}/{senha}")]
        public async Task<IActionResult> RedefinirSenha(string busca, string senha)
        {
            if (busca is null) return BadRequest("Erro: Informe o seu email");
            if (string.IsNullOrEmpty(senha)) return BadRequest("Erro: Informe a nova senha");
            var cliente = await _cliente.BuscarCliente(busca);
            if (cliente is null) return BadRequest("Erro: Não existe nenhum usuário com esses dados");
            var response = await _cliente.EditarPerfil(new ClienteDTO { ClienteEmail = cliente.ClienteEmail, ClienteSenha = senha });
            return response.Contains("Sucesso") ? StatusCode(200, response) : StatusCode(400, response);
        }
        
        [HttpDelete, Route("/eliminar/conta")]
        public async Task<IActionResult> EliminarConta(int id)
        {
            var response = await _cliente.EliminarConta(id);
            if (response is null) return StatusCode(400, "Erro: Cliente não encontrado.");
            return response.Contains("Sucesso") ? StatusCode(200, response) : StatusCode(400, response);

        }

        [HttpGet, Route("/listar/cliente")]
        public async Task<IActionResult> ListarClientes()
        {
            return StatusCode(200, await _cliente.ListarClientes());

        }

        [HttpGet, Route("/buscar/cliente/{busca}")]
        public async Task<IActionResult> BuscarCliente(string busca)
        {
            var response = await _cliente.BuscarCliente(busca);
            return response is not null ? StatusCode(200, response) : 
            StatusCode(400, "Cliente não encontrado");
        }
       
        
    }
}
