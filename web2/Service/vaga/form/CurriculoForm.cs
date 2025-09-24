using System.ComponentModel.DataAnnotations;

namespace web2.Service.vaga.form
{
    public class CurriculoForm
    {
        public string? CurTxMotivacao { get; set; }
        [Required(ErrorMessage = "O campo Nível de Ensino é obrigatório.")]
        public string? CurTxNivelEnsino { get; set; }
        [Required(ErrorMessage = "O campo Formação é obrigatório.")]
        public string? CurTxCursoFormacao { get; set; }
        public string? CurTxIdiomas { get; set; }
        public string? CurTxDescricao { get; set; }
        public string? CurTxPortfolio { get; set; }
    }
}
