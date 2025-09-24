using web2.Model.Vaga;

namespace web2.Repository.Vaga
{
    public interface ICandidatoRepository
    {
        void Save(CandidatoEntidade entidade, long usuNrId);
        CandidatoEntidade? FindById(long canNrId);
        bool existsByCanTxEmailAndCanTxCpf(string canTxEmail, string canTxCpf);
    }
}
