using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using web2.Model.Vaga;
using web2.Model.Vaga.@enum;

namespace web2.Service.vaga.form
{
    public class VagaForm
    {

        [Required(ErrorMessage = "O campo Modalidade é obrigatório.")]

        public ModalidadeEnum? VagTxModalidade { get; set; }

        [Required(ErrorMessage = "O campo Tipo Vaga é obrigatório.")]
        public TipoVagaEnum? VagTxTipo { get; set; }

        [Required(ErrorMessage = "O campo Nível Ensino é obrigatório.")]
        public ExperienciaEnum? VagTxExperiencia { get; set; }

        [Required(ErrorMessage = "O campo Título é obrigatório.")]
        [MaxLength(256, ErrorMessage = "O nível de ensino deve ter no máximo 256 caracteres.")]
        public string VagTxTitulo { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "A quantidade de vagas deve ser maior que 0.")]
        public int VagNrQuantidade { get; set; }

        //[Required(ErrorMessage = "O campo Nível de Ensino é obrigatório.")]
        //[MaxLength(256, ErrorMessage = "O nível de ensino deve ter no máximo 256 caracteres.")]
        //public string VagTxNivelEnsino { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Formação é obrigatório.")]
        public FormacaoEnum? VagTxFormacao { get; set; }

        [Required(ErrorMessage = "O campo decrição é obrigatório.")]

        [MaxLength(256, ErrorMessage = "A descrição deve ter no máximo 256 caracteres.")]
        public string VagTxDescricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo requisitos é obrigatório.")]
        [MaxLength(256, ErrorMessage = "Os requisitos devem ter no máximo 256 caracteres.")]
        public string VagTxRequisitos { get; set; } = string.Empty;

        [Range(1, 168, ErrorMessage = "A carga horária deve ser entre 1 e 168 horas.")]
        public int VagNrCargaHorariaSemanal { get; set; }

        [Required(ErrorMessage = "O campo Data Limite é obrigatório.")]
        public DateTime? VagaDtLimite { get; set; }
    }
}
