using System.ComponentModel.DataAnnotations;

namespace web2.Service.autenticacao.form
{
    public class LoginForm
    {
        [Required(ErrorMessage = "O campo email é obrigatório.")]
        [MaxLength(256, ErrorMessage = "O email deve ter no máximo 256 caracteres.")]
        [EmailAddress(ErrorMessage = "email inválido")]
        public required string UsuTxEmail { get; set; }

        [Required(ErrorMessage = "O campo senha é obrigatório.")]
        [MaxLength(512, ErrorMessage = "A senha deve ter no máximo 512 caracteres.")]
        [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
        public string UsuTxSenha { get; set; } = string.Empty;
    }
}
