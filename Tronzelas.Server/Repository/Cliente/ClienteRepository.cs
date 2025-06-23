using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Cryptography;

namespace Tronzelas.Server.Repository.Cliente;

public class ClienteRepository(AppDbContext context) : IClienteRepository
{
    private readonly AppDbContext _context = context;

        public async Task<string> CriarConta(ClienteModel cliente)
        {
            await _context.Tabelacliente.AddAsync(cliente);
            return await _context.SaveChangesAsync() > 0 ? "Sucesso: Conta criada com sucesso!":
            "Erro: Não foi possivel criar conta";
        }
        
        public async Task<ClienteModel?> LogarConta(ClienteModel cliente)
        {
            var query = from client in _context.Tabelacliente
            where  client.Email.ToLower() == cliente.Email.ToLower() &&
                   client.Estadoconta == "ativada"
            select client;
            var c = await query.FirstOrDefaultAsync();
            if (c == null)
                return null;
            bool isValid = Sha3PasswordHasher.VerifyPassword(cliente.Senha, c.Senha, 600_000);
            return isValid ? c : null;
        }

        public async Task<string> EditarPerfil(ClienteModel cliente)
        {
            _context.Tabelacliente.Update(cliente);
            return await _context.SaveChangesAsync() > 0 ? "Sucesso: Perfil editado com sucesso" : 
             "Erro: Não conseguimos editar o Perfil";
        }

        public async Task<string?> EliminarConta(ClienteModel cliente)
        {
            _context.Remove(cliente);
            return await _context.SaveChangesAsync() > 0 ? "Sucesso: Conta eliminada com sucesso" : 
            "Erro: Não conseguimos eliminar conta";
        }
        

        public async Task<IEnumerable<ClienteModel>> ListarClientes()
        {
            return await _context.Tabelacliente.ToListAsync();
        }

        public async Task<ClienteModel?> BuscarCliente(ClienteModel cliente)
        {
            var query = from client in _context.Tabelacliente
            where client.Id == cliente.Id || client.Email.ToLower() == cliente.Email.ToLower()
            || client.Nome == cliente.Nome || client.BI == cliente.BI || (client.Telefone.Substring(4) == cliente.Telefone)
            select client;
            return await query.FirstOrDefaultAsync();
        }

        

    
}
