using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Foto;

public class FotoRepository (AppDbContext context) : IFotoRepository
{
    private readonly AppDbContext _context = context;

    public async Task<FotoModel?> BuscarFoto(FotoModel foto)
    {
        var query = from fot in _context.Tabelafoto
        where fot.Id == foto.Id
        select fot;
        return await query.FirstOrDefaultAsync();
    }

    public async Task<string> CarregarImagem(FotoModel foto)
    {
        await _context.Tabelafoto.AddAsync(foto);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Imagem cadastrada com sucesso!":
        "Erro: Não foi possivel cadastrar esta imagem";
    }

    

    public async Task<string> EliminarImagem(FotoModel foto)
    {
        _context.Tabelafoto.Remove(foto);
        return await _context.SaveChangesAsync() > 0 ?  "Sucesso: Imagem removida com sucesso!":
        "Erro: Não foi possivel remover esta imagem";
        
    }
   

    public async Task<IEnumerable<FotoModel>> ListarImagens(int LoteFk)
    {
        return await _context.Tabelafoto.Where(l => l.LoteFk == LoteFk).ToListAsync();
    }
}
