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

        private readonly StoragePath = "C:/Users/Ruben HR/Imagens/StorageTronzelasMain";

        [HttpPost, Route("/cadastrar/funcionario")]
        public async Task<IActionResult> CadastrarFuncionario([FromForm] FuncionarioDTO funcionario)
        {
            if(funcionario == null) return BadRequest("Erro: Informe os dados do funcionário");
            if(funcionario.Files == null) return BadRequest("Selecione a imagem do funcionário");

            string fullpath = Path.Combine(StoragePath, "Funcionario-avatar");

            return OK();

        }
    }
}
