using web2.Model.Autenticacao;
using System.Security.Claims;
using System.Text;
using web2.Config;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using web2.Repository.Autenticacao;

namespace web2.Service.Seguranca
{
    public class TokenServiceImpl
    {
        private readonly IPerfilRepository _perfilRepository;

        public TokenServiceImpl(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;
        }

        public string GerarToken(UsuarioEntidade usuario)
        {
            var perfilEntidade = _perfilRepository.findById(usuario.PerNrId) ?? throw new Exception("Perfil não encontrado");
            var key = Encoding.ASCII.GetBytes(Key.Secret);

            var tokenConfig = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("usuNrId", usuario.UsuNrId.ToString()),
                    new Claim("usuTxNome", usuario.UsuTxNome),
                    new Claim(ClaimTypes.Role, perfilEntidade.PerTxNome.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(10),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenConfig);
            var tokenString = tokenHandler.WriteToken(token);

            return tokenString;
        }
    }
}
