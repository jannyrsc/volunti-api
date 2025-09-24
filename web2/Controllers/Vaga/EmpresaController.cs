using Microsoft.AspNetCore.Mvc;
using web2.Config;
using web2.Repository.Vaga;
using web2.Service.vaga;
using web2.Service.vaga.form;
using web2.Service.vaga.impl;
using web2.Service.viacep.dto;
using Microsoft.AspNetCore.Authorization;

namespace web2.Controllers.Vaga
{
    [ApiController]
    [Route("api/v1/empresas")]
    public class EmpresaController : ControllerBase
    {

        private readonly VagaServiceImpl _vagaServiceImpl;
        private readonly IEmpresaService _empresaService;

        public EmpresaController(VagaServiceImpl vagaServiceImpl, IEmpresaService empresaService)
        {
            _vagaServiceImpl = vagaServiceImpl;
            _empresaService = empresaService;
        }

        [HttpPost("vagas/cadastrar")]
        [Authorize(Roles = "Administrador")]
        public IActionResult CadastrarVaga([FromBody] VagaForm vaga)
        {
            this._vagaServiceImpl.CriarOuAtualizarVaga(vaga, null);

            // Retorna um status 201 Created com a URI do recurso recém-criado
            return Created("/api/v1/vagas", ApiResponseVoid
                            .CreateBuilder()
                            .WithStatus(201)
                            .Build());
        }
 

        [HttpPut("vagas/atualizar/{vagNrId}")]
        public IActionResult AtualizarVaga([FromBody] VagaForm vaga, [FromRoute] long vagNrId)
        {
            this._vagaServiceImpl.CriarOuAtualizarVaga(vaga, vagNrId);
            // Retorna status 200 OK 
            return Ok(ApiResponseVoid
                    .CreateBuilder()
                    .WithStatus(200)
                    .Build());
        }

        [HttpPost("cadastrar")]
        [Authorize(Roles = "Administrador")]
        public IActionResult CadastrarEmpresa([FromBody] EmpresaForm empresa)
        {
            this._empresaService.CadastrarEmpresaOuAtualizar(empresa, null);

            // retorna o status 201 e a URI do recurso
            return Created("/api/v1/empresas", ApiResponseVoid
                            .CreateBuilder()
                            .WithStatus(201)
                            .Build());  
        }

        [HttpPut("atualizar/{empNrId}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult AtualizarEmpresa([FromBody] EmpresaForm empresa, [FromRoute] long empNrId)
        {
            this._empresaService.CadastrarEmpresaOuAtualizar(empresa, empNrId);
            // Retorna status 200 OK
            return Ok(ApiResponseVoid
                    .CreateBuilder()
                    .WithStatus(200)
                    .Build());
        }
    }
}
