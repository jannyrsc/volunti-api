using web2.Model.Autenticacao;
using web2.Repository.Autenticacao;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using web2.Config.Exceptions;

namespace web2.Service.Autenticacao.Impl
{
    public class AutenticacaoBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AutenticacaoBase(IUsuarioRepository usuarioRepository, IHttpContextAccessor httpContextAccessor)
        {
            _usuarioRepository = usuarioRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public UsuarioEntidade BuscarUsuarioAutenticado()
        {
            var claimsId = _httpContextAccessor.HttpContext?.User.FindFirst("usuNrId")?.Value;

            long usuNrId = long.Parse(claimsId ?? throw new ViolacaoDeRegraException("Usuário não autenticado."));

            var usuario = _usuarioRepository.FindById(usuNrId)
                ?? throw new RecursoNaoEncontradoException("Não foi possível localizar usuário.");

            return usuario;
        }
    }
}
