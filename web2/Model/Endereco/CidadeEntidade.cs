using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web2.Model.Endereco
{
    [Table("cidades", Schema = "endereco")]
    public class CidadeEntidade
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("cid_nr_id")]
        public long CidNrId { get; set; }

        [Column("cid_tx_nome")]
        public string CidTxNome { get; set; }

        [Column("est_nr_id")]
        public long EstNrId { get; set; }

        [Column("cid_nr_codigo_ibge")]
        public string CidNrCodigoIbge { get; set; }

        public CidadeEntidade( string cidTxNome, long estNrId, string cidNrCodigoIbge)
        {
            CidTxNome = cidTxNome;
            EstNrId = estNrId;
            CidNrCodigoIbge = cidNrCodigoIbge;
        }
    }
}
