using web2.Model.Autenticacao;
using web2.Repository.Autenticacao;

namespace web2.Service.autenticacao.impl
{
    public class AtenticacaoServiceImpl
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public AtenticacaoServiceImpl(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public UsuarioEntidade Autenticar(string email, string senha)
        {
            var usuario = _usuarioRepository.findByUsuTxEmail(email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(senha, usuario.UsuTxSenha))
            {
                throw new AccessViolationException("Usuário não autenticado");
            }
            return usuario; 
        }
    }
}
