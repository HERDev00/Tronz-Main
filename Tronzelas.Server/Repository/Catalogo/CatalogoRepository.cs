using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Catalogo;

public class CatalogoRepository (AppDbContext context) : ICatalogoRepository
{
    private readonly AppDbContext _context = context;
    
    public async Task<IEnumerable<CatalogoModel>> ListarCatalogos()
    {
        return await _context.Tabelacatalogo.Where(c => c.Id > 1).ToListAsync();
    }


    public async Task<CatalogoModel?> VisualizarCatalogo(CatalogoModel catalogo)
    {
        var query =  from cat in _context.Tabelacatalogo
        where cat.Id == catalogo.Id
        select cat;
        return await query.FirstOrDefaultAsync();  
    }

}
