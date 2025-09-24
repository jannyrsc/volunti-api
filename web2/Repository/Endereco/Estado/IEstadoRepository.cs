using web2.Model.Endereco;

namespace web2.Repository.Endereco.estado
{
    public interface IEstadoRepository
    {
        EstadoEntidade? FindById(long estNrId);
        void Save(EstadoEntidade entidade);
        EstadoEntidade? FindByEstTxSigla(String estTxSigla);
        List<EstadoEntidade> findAll();
    }
}
