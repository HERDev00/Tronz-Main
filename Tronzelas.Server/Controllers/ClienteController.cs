using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Service.Cliente;

namespace Tronzelas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController (IClienteService cliente): ControllerBase
    {
        private readonly IClienteService _cliente = cliente;

        private readonly string Storage = "C:/Users/ruben/images/StorageTronzelas";

        [HttpPost, Route("/criar/conta")]
        public async Task<IActionResult> CadastrarMembro()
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
                    ClienteAvatar = "avatar.jpg",
                    // Documentos anexados
                    Imgrosto = form.Files.GetFile("Rosto"),
                    Imgbifront = form.Files.GetFile("BilheteFrente"),
                    Imgbiback = form.Files.GetFile("BilheteVerso"),

                };

                // Validar os dados recebidos
                if (string.IsNullOrEmpty(cliente.ClienteNome))
                {
                    return BadRequest("O nome do cliente é obrigatório");
                }

                if (string.IsNullOrEmpty(cliente.ClienteBI))
                {
                    return BadRequest("O número do BI é obrigatório");
                }

                // Verificar documentos obrigatórios
                if (cliente.Imgrosto == null)
                {
                    return BadRequest("A fotografia do membro é obrigatória");
                }

                if (cliente.Imgbifront == null || cliente.Imgbiback == null)
                {
                    return BadRequest("As imagens do bilhete de identidade são obrigatórias (frente e verso)");
                }

                // Chamar o serviço para processar o cadastro
                var resultado = await _cliente.CriarConta(cliente);

                return resultado.Contains("sucesso", StringComparison.CurrentCultureIgnoreCase) ?
                 StatusCode(201, resultado) :
                 BadRequest(resultado);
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
            if (response.Contains("Sucesso")) return StatusCode(201, response);
            return StatusCode(500, response);
        }

        [HttpPut, Route("/editar/perfil")]
        public async Task<IActionResult> EditarPerfil(ClienteDTO cliente)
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
       
        
    }
}
