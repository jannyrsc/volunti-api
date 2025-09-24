using Microsoft.AspNetCore.Mvc;
using web2.Config;
using web2.Model.Vaga;
using web2.Repository;
using web2.Repository.Vaga;
using web2.Service.vaga.form;
using web2.Service.vaga.impl;
using web2.Service.Vaga.Dto;

namespace web2.Controllers.Vaga
{
    [ApiController]
    [Route("api/v1/vagas")]
    public class VagaController : ControllerBase
    {

        private readonly VagaServiceImpl _vagaServiceImpl;

        public VagaController(VagaServiceImpl vagaServiceImpl)
        {
            _vagaServiceImpl = vagaServiceImpl;
        }

        [HttpGet]
        public IActionResult ListarVaga([FromQuery] VagaFiltro filtro,[FromQuery] int page = 0, [FromQuery] int size = int.MaxValue)
        {
            return Ok(ApiResponse<PageResponse<VagaDto>>
                    .CreateBuilder()
                    .WithStatus(200)
                    .WithData(this._vagaServiceImpl.Listar(page, size, filtro))
                    .Build());
        }

        [HttpGet("/{vagNrId}")]
        public IActionResult BuscarVagaPorId([FromRoute] long vagNrId)
        {
            return Ok(ApiResponse<VagaEntidade>
                    .CreateBuilder()
                    .WithStatus(200)
                    .WithData(this._vagaServiceImpl.buscarPorId(vagNrId))
                    .Build());
        }
    }
}
