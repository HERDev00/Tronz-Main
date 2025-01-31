using System.ComponentModel.DataAnnotations.Schema;
namespace Tronzelas.Server.Model
{
    [Table("tabelafoto")]
    public class FotoModel
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("pathphoto")]
        public string Path { get; set; } = string.Empty;

        [Column("idlote")]
        public int LoteFk { get; set; }
    
    }
}