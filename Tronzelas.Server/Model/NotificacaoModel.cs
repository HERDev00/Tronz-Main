using System.ComponentModel.DataAnnotations.Schema;
namespace Tronzelas.Server.Model
{
    [Table("tabelanotificacao")]
    public class NotificacaoModel
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("mensagem")]
        public string Mensagem { get; set; } = string.Empty;

        [Column("ddata")]
        public DateTime  Data { get; set; }

        [Column("emissor")]
        public string Emissor { get; set; } = string.Empty;

        [Column("receptor")]
        public string Receptor { get; set; } = string.Empty;

        [Column("funcionariofk")]
        public int FuncionarioFk { get; set; }
        
        [Column("clientefk")]
        public int ClienteFk { get; set; }



    }
}