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
        return await _context.Tabelacatalogo.ToListAsync();
    }

    public async Task<CatalogoModel?> VisualizarCatalogo(int id)
    {
        return await _context.Tabelacatalogo.FirstOrDefaultAsync(x => x.Id == id);  
    }

}
