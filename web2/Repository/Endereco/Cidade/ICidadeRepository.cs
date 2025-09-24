using web2.Model.Endereco;

namespace web2.Repository.Endereco.Cidade
{
    public interface ICidadeRepository
    {
        CidadeEntidade? FindById(long cidNrId);
        void Save(CidadeEntidade entidade);
        CidadeEntidade? findByCodigoIbge(string codIbge);
        List<CidadeEntidade> ListaCidades(long estNrId);
    }
}
