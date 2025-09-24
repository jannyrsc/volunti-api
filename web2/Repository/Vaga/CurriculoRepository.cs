using web2.Config;
using web2.Model.Vaga;

namespace web2.Repository.Vaga
{
    public class CurriculoRepository : ICurriculoRepository
    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();
        public CurriculoEntidade? FindById(long curNrId)
        {
            return this._contextoDeConexao.Curriculos.Find(curNrId);
        }

        public void Save(CurriculoEntidade entidade)
        {
            if (entidade.CurNrId == 0)
            {
                _contextoDeConexao.Curriculos.Add(entidade);
            }
            _contextoDeConexao.SaveChanges();
        }
    }
}
