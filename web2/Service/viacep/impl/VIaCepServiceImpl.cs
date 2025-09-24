using web2.Model.Endereco;
using web2.Repository.Endereco.Cidade;
using web2.Repository.Endereco.estado;
using NUnit.Framework;
using web2.Service.viacep.dto;
using web2.Utils;
using web2.Config.Exceptions;

namespace web2.Service.viacep.impl
{
    public class VIaCepServiceImpl : IViaCepService
    {
        private readonly ICidadeRepository _cidadeRepository;
        private readonly IEstadoRepository _estadoRepository;

        public VIaCepServiceImpl(ICidadeRepository cidadeRepository, IEstadoRepository estadoRepository)
        {
            _cidadeRepository = cidadeRepository;
            _estadoRepository = estadoRepository;
        }

        private static HttpClient sharedClient = new()
        {
            BaseAddress = new Uri("https://viacep.com.br/ws/"),
        };

        EnderecoDto? IViaCepService.BuscarEndereco(string cep)
        {

            var endereco = sharedClient.GetFromJsonAsync<ViaCepDto?>( TextHelper.ManterApenasNumeros(cep) + "/json/").Result;

            if (endereco == null || endereco.Ibge == null)
            {
                throw new RecursoNaoEncontradoException("CEP não encontrado");
            }


            CidadeEntidade? cidadeEntidade = this._cidadeRepository.findByCodigoIbge(endereco.Ibge);


            if (cidadeEntidade == null)
            {

                EstadoEntidade? estadoEntidade = this._estadoRepository.FindByEstTxSigla(endereco.Uf.ToUpper());

                if (estadoEntidade == null)
                {
                    var novoEstado = new EstadoEntidade(TextHelper.RemoverAcentosEMaiusculas(endereco.Estado), endereco.Uf);
                    this._estadoRepository.Save(novoEstado);
                    estadoEntidade = novoEstado;
                }

                var novaCidade = new CidadeEntidade(TextHelper.RemoverAcentosEMaiusculas(endereco.Localidade), estadoEntidade.EstNrId, endereco.Ibge);
                this._cidadeRepository.Save(novaCidade);
                cidadeEntidade = novaCidade;
            }

            return new EnderecoDto(endereco,cidadeEntidade.CidNrId, cidadeEntidade.EstNrId, cidadeEntidade.CidTxNome );
        }

        public List<CidadeEntidade> ListarCidades(long estNrId)
        {
            return this._cidadeRepository.ListaCidades(estNrId);
        }

        public List<EstadoEntidade> ListadorEstados()
        {
            return this._estadoRepository.findAll();
        }
    }
}
