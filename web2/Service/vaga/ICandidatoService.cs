using web2.Repository;
using web2.Service.vaga.dto;
using web2.Service.vaga.form;
using web2.Service.Vaga.Dto;

namespace web2.Service.vaga
{
    public interface ICandidatoService
    {
        void CadastrarOuAtualizarCandidato(CandidatoForm form, long? canNrId);
        void InscreverEmUmaVaga(long vagNrId);
        void DesistirDeUmaVaga(long vagNrId);
        CandidatoDto BuscarCandidatoPorId(long canNrId);
        List<VagaDto> buscarVagas();
    }
}
