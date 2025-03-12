using System.ComponentModel.DataAnnotations.Schema;
namespace Tronzelas.Server.Model
{
    [Table("tabelalote")]
    public class LoteModel
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("tipodecarro")]
        public string Tipodecarro { get; set; } = string.Empty;

        [Column("modelo")]
        public string Modelo { get; set; } = string.Empty;

        [Column("fabricante")]
        public string Fabricante { get; set; } = string.Empty;

        [Column("numerodocarro")]
        public string Numerodocarro { get; set; } = string.Empty;

        [Column("mudancas")]
        public string Mudancas { get; set; } = string.Empty;

        [Column("tipodemotor")]
        public string Tipodemotor { get; set; } = string.Empty;

        [Column("cor")]
        public string  Cor { get; set; } = string.Empty;

        [Column("notas")]
        public string Notas {get; set;} = string.Empty;

        [Column("estadodoveiculo")]
        public string  Estadodoveiculo { get; set; } = string.Empty;

        [Column("idvendedor")]
        public int  VendedorFk { get; set; }

        [Column("precobase")]
        public double PrecoBase { get; set; }
        
        [Column("idcatalogo")]
        public int  CatalogoFk { get; set; }


    }

}