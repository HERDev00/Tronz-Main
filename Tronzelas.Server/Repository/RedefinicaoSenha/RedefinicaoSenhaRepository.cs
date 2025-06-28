using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Cryptography;

namespace Tronzelas.Server.Repository.RedefinicaoSenha;

public class RedefinicaoSenhaRepository(AppDbContext context) : IRedefinicaoSenhaRepository
{
    private readonly AppDbContext _context = context;

    public async Task<string> GuardarCodigo(RedefinicaoSenhaModel redefinicaoSenha)
    {
        await _context.Tabelaredefinicaosenha.AddAsync(redefinicaoSenha);
        return await _context.SaveChangesAsync() > 0
            ? "Sucesso: Código de redefinição de senha guardado com sucesso!"
            : "Erro: Não foi possível guardar o código de redefinição de senha.";
    }

    public async Task<string> VerificarCodigo(RedefinicaoSenhaModel redefinicaoSenha)
    {
        var query = from r in _context.Tabelaredefinicaosenha
                    where r.ClienteFk == redefinicaoSenha.ClienteFk &&
                        !r.FoiUsado &&
                        r.Tentativas < 5 &&
                        r.ExpiraEm > DateTime.UtcNow
                    select r;
        var redefinicao = await query.FirstOrDefaultAsync();
        if (redefinicao == null)
        {
            return "Erro: Excedeu o número de tentativas ou o código expirou.";
        }
        bool isValid = CodigoRedefinicao.VerificarCodigo(redefinicaoSenha.CodigoHash, redefinicao.CodigoHash);
        if (isValid)
        {
            redefinicao.FoiUsado = true;
            redefinicao.Tentativas++;
            redefinicao.CriadoEm = redefinicao.CriadoEm.ToUniversalTime(); 
            redefinicao.ExpiraEm = redefinicao.ExpiraEm.ToUniversalTime();
            redefinicao.CodigoHash = string.Empty; // Opcional: Limpar o código
            _context.Tabelaredefinicaosenha.Update(redefinicao);
            return await _context.SaveChangesAsync() > 0
                ? "Sucesso: Código de redefinição de senha usado com sucesso!"
                : "Erro: Não foi possível usar o código de redefinição de senha.";
        }
        else
        {
            redefinicao.CriadoEm = redefinicao.CriadoEm.ToUniversalTime(); 
            redefinicao.ExpiraEm = redefinicao.ExpiraEm.ToUniversalTime();
            redefinicao.Tentativas++;
            _context.Tabelaredefinicaosenha.Update(redefinicao);
            return await _context.SaveChangesAsync() > 0
            ? "Erro: Código de redefinição de senha inválido. Tentativas restantes: " +
            (5 - redefinicao.Tentativas) + ".": "Erro: Não foi possível verificar o código de redefinição de senha.";
        }
    }
    public async Task<string> LimparCodigos()
    {
        var query = from r in _context.Tabelaredefinicaosenha
                    where r.FoiUsado &&
                        r.Tentativas >= 5 &&
                        r.ExpiraEm <= DateTime.UtcNow
                    select r;

        _context.Tabelaredefinicaosenha.RemoveRange(query);
        return await _context.SaveChangesAsync() > 0?
            "Sucesso: Códigos de redefinição de senha limpos com sucesso!"
            : "Erro: Não foi possível limpar os códigos de redefinição de senha.";
    }
}
