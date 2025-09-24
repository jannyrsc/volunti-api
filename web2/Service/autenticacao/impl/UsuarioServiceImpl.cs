using web2.Model.Autenticacao;
using web2.Service.autenticacao.form;
using web2.Service.Seguranca;

namespace web2.Service.autenticacao.impl
{
    public class UsuarioServiceImpl : IUsuarioService
    {
        private readonly AtenticacaoServiceImpl _atenticacaoServiceImpl;
        private readonly TokenServiceImpl _tokenServiceImpl; 

        public UsuarioServiceImpl(AtenticacaoServiceImpl atenticacaoServiceImpl, TokenServiceImpl tokenServiceImpl)
        {
            _atenticacaoServiceImpl = atenticacaoServiceImpl;
            _tokenServiceImpl = tokenServiceImpl;
        }

        public string Login(LoginForm form)
        {
            UsuarioEntidade usuario = this._atenticacaoServiceImpl.Autenticar(form.UsuTxEmail, form.UsuTxSenha);
            return this._tokenServiceImpl.GerarToken(usuario);
        }
    }
}
