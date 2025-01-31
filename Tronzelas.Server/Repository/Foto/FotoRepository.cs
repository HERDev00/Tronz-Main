using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Foto;

public class FotoRepository (AppDbContext context) : IFotoRepository
{
    private readonly AppDbContext _context = context;
    public async Task<string> CarregarImagem(FotoModel foto)
    {
        var fot = await _context.Tabelafoto.FirstOrDefaultAsync(f => f.Path == foto.Path);
        if(fot is not null) return "Erro: Esta imagem já foi cadastrada no banco";
        await _context.Tabelafoto.AddAsync(foto);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Imagem cadastrada com sucesso!":
        "Erro: Não foi possivel cadastrar esta imagem";
    }

    

    public async Task<string> EliminarImagem(int id)
    {
        var fot = await _context.Tabelafoto.FirstOrDefaultAsync(f => f.Id == id);
        if(fot is null) return "Erro: Esta imagem não existe no banco";

        _context.Tabelafoto.Remove(fot);
        return await _context.SaveChangesAsync() > 0 ?  "Sucesso: Imagem removida com sucesso!":
        "Erro: Não foi possivel remover esta imagem";
        
    }

    public async Task<IEnumerable<FotoModel>> ListarImagens(int LoteFk)
    {
        return await _context.Tabelafoto.Where(l => l.LoteFk == LoteFk).ToListAsync();
    }
}
