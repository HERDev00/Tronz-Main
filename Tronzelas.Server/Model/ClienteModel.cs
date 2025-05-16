using System.ComponentModel.DataAnnotations.Schema;
namespace Tronzelas.Server.Model
{
    [Table("tabelacliente")]
    public class ClienteModel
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

        [Column("bi")]
        public string BI { get; set; } = string.Empty;

        [Column("imgbifront")]
        public string Imgbifront { get; set; } = string.Empty;

        [Column("imgbiback")]
        public string Imgbiback { get; set; } = string.Empty;

        [Column("imgrosto")]
        public string Imgrosto { get; set; } = string.Empty;

        [Column("pais")]
        public string Pais { get; set; } = string.Empty;

        [Column("estadoconta")]
        public string Estadoconta { get; set; } = "desativada";
        
    }
    

}