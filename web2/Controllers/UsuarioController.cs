using Microsoft.AspNetCore.Mvc;
using web2.Config;
using web2.Service.viacep.dto;
using web2.Service.viacep;
using web2.Service.autenticacao.form;
using web2.Service.autenticacao;

namespace web2.Controllers
{
    [ApiController]
    [Route("api/v1/usuarios")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("login")]
        public IActionResult realizarLogin([FromBody] LoginForm form)
        {
            var token = this._usuarioService.Login(form);
            return Ok(ApiResponse<string>
                 .CreateBuilder()
                 .WithStatus(200)
                 .WithData(token)
                 .Build());
        }
    }
}
