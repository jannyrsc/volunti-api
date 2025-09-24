using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using web2.Config;
using web2.Repository;
using web2.Service.vaga;
using web2.Service.vaga.form;
using web2.Service.Vaga.Dto;

namespace web2.Controllers.Vaga
{
    [ApiController]
    [Route("api/v1/candidatos")]
    public class CandidatoController : ControllerBase
    {
        private readonly ICandidatoService _candidatoService;
        private readonly ICurriculoService _curriculoService;

        public CandidatoController(ICandidatoService candidatoService, ICurriculoService curriculoService)
        {
            _candidatoService = candidatoService;
            _curriculoService = curriculoService;
        }

        [HttpPost("cadastrar")]
        public IActionResult Cadastrar([FromBody] CandidatoForm form)
        {
            this._candidatoService.CadastrarOuAtualizarCandidato(form, null);

            // Retorna status 201 Created com a URI do recurso recém-criado
            return Created("/api/v1/candidatos", ApiResponseVoid
                              .CreateBuilder()
                              .WithStatus(201)
                              .Build());
        }

        [HttpPut("atualizar/{canNrId}")]
        [Authorize(Roles = "Usuario")]
        public IActionResult AtualizarEmpresa([FromBody] CandidatoForm form, [FromRoute] long canNrId)
        {
            this._candidatoService.CadastrarOuAtualizarCandidato(form, canNrId);
            // Retorna status 200 OK 
            return Ok(ApiResponseVoid
                    .CreateBuilder()
                    .WithStatus(200)
                    .Build());
        }

        [HttpPost("vagas/inscricoes/{vagNrId}")]
        [Authorize(Roles = "Usuario")]
        public IActionResult CadastrarEmVaga([FromRoute] long vagNrId)
        {
            this._candidatoService.InscreverEmUmaVaga(vagNrId);
            // Retorna status 201 Created indicando que a inscrição foi bem-sucedida
            return Created("/api/v1/candidatos/vagas/inscricoes", ApiResponseVoid
                            .CreateBuilder()
                            .WithStatus(201)
                            .Build());
        }

        [HttpPatch("vagas/desistencias/{vagNrId}")]
        [Authorize(Roles = "Usuario")]
        public IActionResult DesistirDaVaga([FromRoute] long vagNrId)
        {
            this._candidatoService.DesistirDeUmaVaga(vagNrId);

            // Retorna status 204 No Content indicando que a ação foi bem-sucedida, mas sem dados para retornar
            return NoContent();
        }

        [HttpPost("curriculos/cadastrar")]
        [Authorize(Roles = "Usuario")]
        public IActionResult CadastrarCurriculo([FromBody] CurriculoForm form)
        {
            this._curriculoService.CadastrarOuAtualizarCurriculo(form, null);
            return Ok(ApiResponseVoid
                     .CreateBuilder()
                     .WithStatus(200)
                     .Build());
        }

        [HttpPut("curriculos/atualizar/{curNrId}")]
        [Authorize(Roles = "Usuario")]
        public IActionResult AtualizarCurriculo([FromBody] CurriculoForm form,[FromRoute] long curNrId)
        {
            this._curriculoService.CadastrarOuAtualizarCurriculo(form, curNrId);
            return Ok(ApiResponseVoid
                     .CreateBuilder()
                     .WithStatus(200)
                     .Build());
        }

        [HttpGet("vagas")]
        [Authorize(Roles = "Usuario")]
        public IActionResult ListarVagasDoCandidato()
        {
            return Ok(ApiResponse<List<VagaDto>>
                    .CreateBuilder()
                    .WithStatus(200)
                    .WithData(this._candidatoService.buscarVagas())
                    .Build());
        }
    }
}