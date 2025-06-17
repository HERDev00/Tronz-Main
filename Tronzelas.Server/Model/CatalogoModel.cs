using System.ComponentModel.DataAnnotations.Schema;

namespace Tronzelas.Server.Model
{
    [Table("tabelacatalogo")]
    public class CatalogoModel
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("titulo")]
        public string Titulo { get; set; } = string.Empty;

        [Column("imagem")]
        public string Imagem { get; set; } = string.Empty;

        [Column("ddata")]
        public DateTime Data { get; set; }

        [Column("descricao")]
        public string Descricao { get; set; } = string.Empty;
        [Column("status")]
        public string Status { get; set; } = "desativado";

    }
}