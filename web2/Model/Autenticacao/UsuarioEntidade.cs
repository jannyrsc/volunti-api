using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web2.Model.Autenticacao
{
    [Table("usuarios", Schema = "autenticacao")]
    public class UsuarioEntidade
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("usu_nr_id")]
        public long UsuNrId { get; set; }

        [Column("usu_tx_email")]
        public string UsuTxEmail { get; set; } = string.Empty;

        [Column("usu_tx_nome")]
        public string UsuTxNome { get; set; } = string.Empty;

        [Column("per_nr_id")]
        public long PerNrId { get; set; }
        [Column("usu_tx_senha")]
        public string? UsuTxSenha { get; set; }
    }
}
