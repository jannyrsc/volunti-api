using web2.Service.autenticacao.form;

namespace web2.Service.autenticacao
{
    public interface IUsuarioService
    {
       String Login(LoginForm form);
    }
}
