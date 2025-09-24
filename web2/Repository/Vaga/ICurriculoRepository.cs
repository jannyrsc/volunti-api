using web2.Model.Vaga;

namespace web2.Repository.Vaga
{
    public interface ICurriculoRepository
    {
        void Save(CurriculoEntidade entidade);
        CurriculoEntidade? FindById(long curNrId);
    }
}
