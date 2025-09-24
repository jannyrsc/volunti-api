using web2.Model.Vaga;

namespace web2.Repository.Vaga
{
    public interface IVagaCandidatoRepository
    {
        void Save(VagaCandidatoEntidade entidade);
        VagaCandidatoEntidade? FindByVagNrIdAndCanNrId(long vagNrId, long canNrId);
    }
}
