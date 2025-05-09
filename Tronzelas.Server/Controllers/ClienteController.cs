using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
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
                    ClienteEstadoconta = false,
                    // Documentos anexados
                    Imgrosto = form.Files.GetFile("Rosto"),
                    Imgbifront = form.Files.GetFile("BilheteFrente"),
                    Imgbiback = form.Files.GetFile("BilheteVerso"),

                };

                // Chamar o serviço para processar o cadastro
                var response = await _cliente.CriarConta(cliente);
                if (response.Contains("Sucesso")) return StatusCode(201, response);
            return StatusCode(500, response);

               /* 
                var response = await _isms.EnviarSMS(sms);
                if(response is null) return BadRequest();
                if(response.Sucesso) return Ok(response.Mensagem);

                return StatusCode(500, "Erro interno");

                return resultado.Contains("sucesso", StringComparison.CurrentCultureIgnoreCase) ?
                 StatusCode(201, resultado) :
                 BadRequest(resultado);*/
            }
            catch(System.Exception ex)
            {
                return StatusCode(500, $"Ocorreu um erro interno ao processar a solicitação:\n{ex}");
            }
        }

        [HttpPost, Route("/logar/conta")]
        public async Task<IActionResult> LogarConta(ClienteDTO cliente)
        {
            var response = await _cliente.LogarConta(cliente);
            if (response is not null) return StatusCode(201, response);
            return StatusCode(500, "As credenciais estão incorretas ou não existem.");
        }

        [HttpPut, Route("/editar/perfil")]
        public async Task<IActionResult> EditarPerfil(ClienteCadastrarDTO cliente)
        {
            var response = await _cliente.EditarPerfil(cliente);
            return response.Contains("Sucesso") ? StatusCode(200, response) : StatusCode(400, response);
        }

        [HttpDelete ,Route("/eliminar/conta")]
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

        [HttpGet, Route("/buscar/cliente/{id}")]
        public async Task<IActionResult> BuscarCliente(int id)
        {
            var response = await _cliente.BuscarCliente(id);
            return response is not null ? StatusCode(200, response) : 
            StatusCode(400, "Cliente não encontrado");
        }
       
        
    }
}
