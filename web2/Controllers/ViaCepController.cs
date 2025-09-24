using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using web2.Config;
using web2.Config.Exceptions;
using web2.Model.Endereco;
using web2.Service.vaga.form;
using web2.Service.vaga.impl;
using web2.Service.viacep;
using web2.Service.viacep.dto;
using web2.Service.viacep.impl;

namespace web2.Controllers
{
    [ApiController]
    [Route("api/v1/via-cep")]
    public class ViaCepController :ControllerBase
    {
        private readonly IViaCepService _viaCepService;

        public ViaCepController(IViaCepService viaCepService)
        {
            _viaCepService = viaCepService;
        }

        [HttpGet("buscar-endereco/{cep}")]
        public IActionResult buscarEndereco([FromRoute] string cep)
        {
            var viaCepDto = _viaCepService.BuscarEndereco(cep);
            return Ok(ApiResponse<EnderecoDto>
                 .CreateBuilder()
                 .WithStatus(200)
                 .WithData(viaCepDto)
                 .Build());
        }

        [HttpGet("cidades/{estNrId}")]
        [Authorize]
        public IActionResult buscarCidades([FromRoute] long estNrId)
        {
            var cidades = _viaCepService.ListarCidades(estNrId);
            return Ok(ApiResponse<List<CidadeEntidade>>
                 .CreateBuilder()
                 .WithStatus(200)
                 .WithData(cidades)
                 .Build());
        }

        [HttpGet("estados")]
        [Authorize]
        public IActionResult buscarEstados()
        {
            var estados = _viaCepService.ListadorEstados();
            return Ok(ApiResponse<List<EstadoEntidade>>
                 .CreateBuilder()
                 .WithStatus(200)
                 .WithData(estados)
                 .Build());
        }
    }
}
