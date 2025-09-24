using web2.Model.Vaga;
using web2.Service.vaga.form;
using web2.Service.Vaga.Dto;

namespace web2.Repository.Vaga
{
    public interface IVagaRepository
    {
        void Save(VagaEntidade entidade);
        VagaEntidade? FindById(long vagNrId);
        PageResponse<VagaDto> Listar(int page, int size, VagaFiltro filtro);
        public List<VagaDto> listarVagasDoUsuario(long canNrId);

        public List<VagaEntidade> listarVagasDaEmpresa(long empNrId);
    }
}
