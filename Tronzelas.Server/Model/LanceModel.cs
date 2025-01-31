using System.ComponentModel.DataAnnotations.Schema;
namespace Tronzelas.Server.Model
{
   [Table("tabelalance")]
    public class LanceModel
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("valor")]
        public double Valor { get; set; } = 0;

        [Column("ddata")]
        public DateTime Data { get; set; } 
        
        [Column("estado")]
        public bool Estado { get; set; } = true;

        [Column("idleilao")]
        public int LeilaoFk { get; set; }
        
        [Column("idcliente")]
        public int ClienteFk { get; set; }
    }
}