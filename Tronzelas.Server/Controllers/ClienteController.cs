using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Sms;
using Tronzelas.Server.Service.Cliente;
using Tronzelas.Server.Service.Sms;
using Tronzelas.Server.URL;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController (IClienteService cliente, ISMS isms): ControllerBase
    {
        private readonly IClienteService _cliente = cliente;
        private readonly ISMS _isms = isms;
        private EnviarMensagem sms;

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
        public async Task<IActionResult> EditarPerfil(ClienteDTO cliente)
        {
            if (cliente is null) return BadRequest("Erro: Informe os dados do cliente");
            if (cliente.ClienteId < 1) return BadRequest("Erro: Informe o id do cliente");
            
            var response = await _cliente.EditarPerfil(cliente);
            return response.Contains("Sucesso") ? StatusCode(200, response) : StatusCode(400, response);
        }

        [HttpGet, Route("/redefinir/senha/codigo/{busca}/{codigo}")]
        public async Task<IActionResult> RedefinirSenhaCodigo(string busca, string codigo)
        {
            if (busca is null) return BadRequest("Erro: Informe o seu email");
            var cliente = await _cliente.BuscarCliente(busca);
            if (cliente is null) return BadRequest("Erro: Não existe nenhum usuário com esse email");

            var mensagem = new Mensagem
            {
                PhoneNumber = cliente.ClienteTelefone,
                MessageBody = "Seu código de redefinição de senha é: " + codigo + ".\n" +
                            "Por favor, não compartilhe este código com ninguém."
            };
            var sms = new EnviarMensagem
            {
                Mensagem = mensagem
            };
            var i = await _isms.EnviarSMS(sms);

            var smsresp = new SMSResponse
            {
                Sucesso = i.Sucesso,
                Mensagem = i.Mensagem
            }; 
            return !smsresp.Sucesso ? StatusCode(200, cliente.ClienteId) : StatusCode(400);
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
