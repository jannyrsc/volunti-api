using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web2.Model.Vaga
{
    [Table("vagas_candidatos", Schema = "vaga")]
    public class VagaCandidatoEntidade
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("vac_nr_id")]
        public long VacNrID { get; set; }

        [Column("vag_nr_id")]
        public long VagNrID { get; set; }

        [Column("can_nr_id")]
        public long CanNrID { get; set; }

        [Column("vac_tm_inscricao")]
        public DateTime VacTmInscricao { get; set; } = DateTime.UtcNow;

        [Column("vac_bl_ativa")]
        public bool? vacBlAtiva { get; set; }
    }
}
