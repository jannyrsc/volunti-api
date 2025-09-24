using Microsoft.EntityFrameworkCore;
using web2.Config;
using web2.Model.Autenticacao;
using web2.Model.Autenticacao.Enums;

namespace web2.Repository.Autenticacao
{
    public class PerfilRepository : IPerfilRepository

    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();

        public List<PerfilEntidade> FindAll()
        {
            return this._contextoDeConexao.Perfis.AsNoTracking().ToList();
        }

        public PerfilEntidade? findById(long perNrId)
        {
            return this._contextoDeConexao.Perfis.Find(perNrId);
        }

        public PerfilEntidade? FindByPerTxNome(PerfilEnum perTxNome)
        {
            return this._contextoDeConexao.Perfis.FirstOrDefault(per => per.PerTxNome == perTxNome);
        }

        public void Save(PerfilEntidade entidade)
        {
            this._contextoDeConexao.Perfis.Add(entidade);
            this._contextoDeConexao.SaveChanges();
        }

        public void SaveAll(List<PerfilEntidade> Perfis)
        {
            this._contextoDeConexao.Perfis.AddRange(Perfis);
            this._contextoDeConexao.SaveChanges();
        }

    }
}
