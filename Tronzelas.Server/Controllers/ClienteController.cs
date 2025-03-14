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
        public async Task<IActionResult> CriarConta([FromForm] ClienteDTO clientee)
        {
            if(clientee == null) return BadRequest("Erro: Informe os dados do cliente!");
            
            var response = await _cliente.CriarConta(clientee);
            if (response.Contains("Sucesso")) return StatusCode(201, response);
            return StatusCode(500, response);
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
