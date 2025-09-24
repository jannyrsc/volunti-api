using web2.Model.Endereco;
using web2.Service.viacep.dto;

namespace web2.Service.viacep
{
    public interface IViaCepService
    {
        EnderecoDto? BuscarEndereco(string cep);
        List<CidadeEntidade> ListarCidades(long estNrId);
        List<EstadoEntidade> ListadorEstados();
    }
}
