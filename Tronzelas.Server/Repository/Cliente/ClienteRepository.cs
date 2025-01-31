using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Cliente;

public class ClienteRepository(AppDbContext context) : IClienteRepository
{
    private readonly AppDbContext _context = context;

        public async Task<string> CriarConta(ClienteModel cliente)
        {
            var p = await _context.Tabelacliente.FirstOrDefaultAsync(x=> x.Nome==cliente.Nome);

            if(p is not null) return "Erro: A conta que deseja cadastrar já existe no sistema";

            await _context.Tabelacliente.AddAsync(cliente);

            return await _context.SaveChangesAsync() > 0 ? "Sucesso: Conta criada com sucesso!":
            "Erro: Não foi possivel criar conta";
        }
        

        public async Task<string> EditarPerfil(ClienteModel cliente)
        {
            var p = await _context.Tabelacliente.FirstOrDefaultAsync(x => x.Id == cliente.Id);
           if (p is null) return "Erro: O perfil que pretende editar não existe no banco";

            p.Nome = cliente.Nome;
            p.Email = cliente.Email;
            p.Telefone = cliente.Telefone;
            p.Avatar = cliente.Avatar;
            p.Senha = cliente.Senha;
            p.BI = cliente.BI;
            p.Pais = cliente.Pais;
            p.Morada = cliente.Morada;

            return await _context.SaveChangesAsync() > 0 ? "Sucesso: Perfil editado com sucesso" : 
            "Erro: Não conseguimos editar o Perfil";
        }

        public async Task<string?> EliminarConta(int id)
        {
            if(id < 1) return "Erro: Informe o id da cargo que deseja eliminar";

            var p = await _context.Tabelacliente.FirstOrDefaultAsync(x => x.Id == id);

            if (p is null) return "Erro: A conta que pretende eliminar não existe no banco";

            _context.Remove(p);

            return await _context.SaveChangesAsync() > 0 ? "Sucesso: Conta eliminada com sucesso" : 
            "Erro: Não conseguimos eliminar conta";
        }

        public async Task<IEnumerable<ClienteModel>> ListarClientes()
        {
            return await _context.Tabelacliente.ToListAsync();
        }

        public async Task<IEnumerable<LoteModel>> ListarLotePorVendedor(int vendedorFk)
        {
            return await _context.Tabelalote.Where(l => l.VendedorFk == vendedorFk).ToListAsync();
        }
}
