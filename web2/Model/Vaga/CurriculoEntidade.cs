using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web2.Model.Vaga
{
    [Table("curriculos", Schema = "vaga")]
    public class CurriculoEntidade
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("cur_nr_id")]
        public long CurNrId { get; set; }

        [Column("cur_tx_motivacao")]
        public string? CurTxMotivacao { get; set; }
        [Column("cur_tx_portfolio")]
        public string? CurTxPortfolio { get; set; }
        [Column("cur_tx_descricao")]
        public string? CurTxDescricao{ get; set; }

        [Column("cur_tx_nivel_ensino")]
        public string? CurTxNivelEnsino { get; set; }

        [Column("cur_tx_curso_formacao")]
        public string? CurTxCursoFormacao { get; set; }

        [Column("cur_tx_idiomas")]
        public string? CurTxIdiomas { get; set; }
    }
}
