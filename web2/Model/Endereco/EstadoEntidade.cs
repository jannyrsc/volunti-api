using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web2.Model.Endereco
{
    [Table("estados", Schema ="endereco")]
    public class EstadoEntidade
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("est_nr_id")]
        public long EstNrId { get; set; }

        [Column("est_tx_nome")]
        public string EstTxNome { get; set; }

        [Column("est_tx_sigla")]
        public string EstTxSigla { get; set; }

        public EstadoEntidade(string estTxNome, string estTxSigla)
        {
            EstTxNome = estTxNome;
            EstTxSigla = estTxSigla;
        }
    }
}
