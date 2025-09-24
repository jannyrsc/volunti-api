using System.ComponentModel.DataAnnotations;

namespace web2.Service.vaga.form
{
    public class EmpresaForm
    {
        [Range(1, int.MaxValue, ErrorMessage = "Você deve informar a cidade.")]
        public int CidNrId { get; set; }

        [Required(ErrorMessage = "O campo CNPJ é obrigatório.")]
        [MaxLength(14, ErrorMessage = "O CNPJ deve ter no máximo 14 caracteres.")]
        public string EmpTxCnpj { get; set; } = string.Empty;

       
        public string EmpTxRazaoSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Telefone é obrigatório.")]

        [MaxLength(11, ErrorMessage = "O telefone deve ter no máximo 11 caracteres.")]
        public string EmpTxTelefone { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Número é obrigatório.")]
        [MaxLength(11, ErrorMessage = "O número deve ter no máximo 11 caracteres.")]
        public string EmpTxNumero { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Rua é obrigatório.")]
        [MaxLength(11, ErrorMessage = "A rua deve ter no máximo 11 caracteres.")]
        public string EmpTxRua { get; set; } = string.Empty;


        [Required(ErrorMessage = "O campo CEP é obrigatório.")]
        [MaxLength(8, ErrorMessage = "O CEP deve ter no máximo 8 caracteres.")]
        public string EmpTxCep { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Logradouro é obrigatório.")]
        [MaxLength(256, ErrorMessage = "O logradouro deve ter no máximo 256 caracteres.")]
        public string EmpTxLogradouro { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo email é obrigatório.")]
        [MaxLength(256, ErrorMessage = "O email deve ter no máximo 256 caracteres.")]
        public string EmpTxEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo sebga é obrigatório.")]
        [MaxLength(512, ErrorMessage = "A senha deve ter no máximo 512 caracteres.")]
        [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
        public string empTxSenha { get; set; } = string.Empty;
    }
}
