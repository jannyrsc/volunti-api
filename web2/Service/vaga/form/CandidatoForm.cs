using System.ComponentModel.DataAnnotations;

namespace web2.Service.vaga.form
{
    public class CandidatoForm
    {
        [Range(1, int.MaxValue, ErrorMessage = "Você deve informar a cidade.")]
        public int CidNrId { get; set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        [MaxLength(256, ErrorMessage = "O nome deve ter no máximo 256 caracteres.")]
        public string? CanTxNome { get; set; }

        [Required(ErrorMessage = "O campo CPF é obrigatório.")]
        [MaxLength(11, ErrorMessage = "O CPF deve ter no máximo 11 caracteres.")]
        public string? CanTxCpf { get; set; }

        [Required(ErrorMessage = "O campo Celular é obrigatório.")]

        [MaxLength(11, ErrorMessage = "O celular deve ter no máximo 11 caracteres.")]
        public string? CanTxCelular { get; set; }

        [Required(ErrorMessage = "O campo Rua é obrigatório.")]
        [MaxLength(11, ErrorMessage = "A rua deve ter no máximo 11 caracteres.")]
        public string CanTxRua { get; set; } = string.Empty;


        [Required(ErrorMessage = "O campo CEP é obrigatório.")]
        [MaxLength(8, ErrorMessage = "O CEP deve ter no máximo 8 caracteres.")]
        public string? CanTxCep { get; set; }

        [Required(ErrorMessage = "O campo Logradouro é obrigatório.")]
        [MaxLength(256, ErrorMessage = "O logradouro deve ter no máximo 256 caracteres.")]
        public string? CanTxLogradouro { get; set; }

        [Required(ErrorMessage = "O campo email é obrigatório.")]
        [MaxLength(256, ErrorMessage = "O email deve ter no máximo 256 caracteres.")]
        [EmailAddress(ErrorMessage = "email inválido")]
        public  string? CanTxEmail { get; set; }

        [Required(ErrorMessage = "O campo senha é obrigatório.")]
        [MaxLength(512, ErrorMessage = "A senha deve ter no máximo 512 caracteres.")]
        [MinLength(8, ErrorMessage = "A senha deve ter no máximo 8 caracteres.")]
        public string? CanTxSenha { get; set; }

    }
}
