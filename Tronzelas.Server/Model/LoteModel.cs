using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Tronzelas.Server.Model
{
    [Table("tabelalote")]
    public class LoteModel
    {
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Column("marca")]
        public string Marca { get; set; } = string.Empty;

        [Column("tipodecarro")]
        public string Tipodecarro { get; set; } = string.Empty;

        [Column("modelo")]
        public string Modelo { get; set; } = string.Empty;

        [Column("fabricante")]
        public string Fabricante { get; set; } = string.Empty;

        [Column("matricula")]
        public string Matricula { get; set; } = string.Empty;

        [Column("mudancas")]
        public string Mudancas { get; set; } = string.Empty;

        [Column("tipodemotor")]
        public string Tipodemotor { get; set; } = string.Empty;

        [Column("cor")]
        public string Cor { get; set; } = string.Empty;

        [Column("notas")]
        public string Notas { get; set; } = string.Empty;

        [Column("estadodoveiculo")]
        public string Estadodoveiculo { get; set; } = string.Empty;

        [Column("idvendedor")]
        public int VendedorFk { get; set; }

        [Column("precobase")]
        public double PrecoBase { get; set; }
        
        [Column("idcatalogo")]
        public int CatalogoFk { get; set; }

        [Column("status")]
        public bool Status { get; set; } = false; 
    }
}