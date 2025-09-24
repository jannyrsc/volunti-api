using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web2.Model.Vaga
{
    [Table("candidatos", Schema = "vaga")]
    public class CandidatoEntidade
    {
        [Key]
        [Column("can_nr_id")]
        public long CanNrId { get; set; }

        [Column("cur_nr_id")]
        public long? CurNrID { get; set; }
        [Column("cid_nr_id")]
        public long CidNrId { get; set; }
        [Column("can_tx_logradouro")]
        public string? CanTxLogradouro { get; set; }
        [Column("can_tx_cep")]
        public string? CanTxCep { get; set; }
        [Column("can_tx_rua")]
        public string? CanTxRua { get; set; }
        [Column("can_tx_celular")]
        public string? CanTxCelular { get; set; }
        [Column("can_tx_cpf")]
        public string? CanTxCpf { get; set; }
    }
}
