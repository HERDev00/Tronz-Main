using System.ComponentModel.DataAnnotations.Schema;
namespace Tronzelas.Server.Model
{
   [Table("tabelaleilao")]
    public class LeilaoModel
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("lanceatual")]
        public double Lanceactual { get; set; } = 0; 
        
        [Column("estado")]
        public bool Estado { get; set; } = false;
        
        [Column("idlote")]
        public int LoteFk { get; set; }

    }
}