using web2.Config;
using web2.Model.Endereco;
using web2.Model.Vaga;
using web2.Repository.Endereco.estado;

namespace web2.Repository.Endereco.Estado
{
    public class EstadoRepository : IEstadoRepository
    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();

        public List<EstadoEntidade> findAll()
        {
            return this._contextoDeConexao.Estados.ToList();
        }

        public EstadoEntidade? FindByEstTxSigla(string estTxSigla)
        {
            return this._contextoDeConexao.Estados.FirstOrDefault(est => est.EstTxSigla == estTxSigla );
        }

        public EstadoEntidade? FindById(long estNrId)
        {
            return this._contextoDeConexao.Estados.Find(estNrId);
        }

        public void Save(EstadoEntidade entidade)
        {
            this._contextoDeConexao.Estados.Add(entidade);
            this._contextoDeConexao.SaveChanges();
        }
    }
}
