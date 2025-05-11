using System.ComponentModel.DataAnnotations.Schema;
namespace Tronzelas.Server.Model
{
    [Table("tabelafuncionario")]
    public class FuncionarioModel
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("telefone")]
        public string Telefone { get; set; } = string.Empty;

        [Column("avatar")]
        public string Avatar { get; set; } = string.Empty;

        [Column("senha")]
        public string Senha { get; set; } = string.Empty;

        [Column("admin")]
        public bool Admin { get; set; } = false;
    
    }
}