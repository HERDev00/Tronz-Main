using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public required DbSet<FuncionarioModel> Tabelafuncionario { get; set; }
    public required DbSet<ClienteModel> Tabelacliente { get; set; }
    public required DbSet<NotificacaoModel> Tabelanotificacao { get; set; }
    public required DbSet<CatalogoModel> Tabelacatalogo { get; set; }
    public required DbSet<LoteModel> Tabelalote { get; set; }
    public required DbSet<FotoModel> Tabelafoto { get; set; }
    public required DbSet<LeilaoModel> Tabelaleilao { get; set; }
    public required DbSet<LanceModel> Tabelalance { get; set; }
    public required DbSet<RedefinicaoSenhaModel> Tabelaredefinicaosenha { get; set; }
}
