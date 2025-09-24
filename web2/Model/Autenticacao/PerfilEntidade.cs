using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using web2.Model.Autenticacao.Enums;

namespace web2.Model.Autenticacao
{
    [Table("perfis", Schema ="autenticacao")]
    public class PerfilEntidade
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("per_nr_id")]
        public long PerNrId { get; set; }

        [Column("per_tx_nome")]
        public PerfilEnum PerTxNome { get; set; }

        [Column("per_tx_descricacao")]
        public string PerTxDescricao { get; set; } = string.Empty;

        public PerfilEntidade( PerfilEnum perTxNome, string perTxDescricao)
        {
            PerTxNome = perTxNome;
            PerTxDescricao = perTxDescricao;
        }
    }

}
