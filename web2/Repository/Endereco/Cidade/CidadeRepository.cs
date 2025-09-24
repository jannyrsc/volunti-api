using web2.Config;
using web2.Model.Endereco;

namespace web2.Repository.Endereco.Cidade
{
    public class CidadeRepository : ICidadeRepository
    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();

        public CidadeEntidade? findByCodigoIbge(string codIbge)
        {
            return this._contextoDeConexao.Cidades
              .FirstOrDefault(c => c.CidNrCodigoIbge == codIbge);
        }


        public CidadeEntidade? FindById(long cidNrId)
        {
            return this._contextoDeConexao.Cidades.Find(cidNrId);
        }

        public List<CidadeEntidade> ListaCidades(long estNrId)
        {
            return this._contextoDeConexao.Cidades
                .Where(cidade => cidade.EstNrId == estNrId)
                .ToList();
        }

        public void Save(CidadeEntidade entidade)
        {
            this._contextoDeConexao.Cidades.Add(entidade);
            this._contextoDeConexao.SaveChanges();
        }

    }
}
