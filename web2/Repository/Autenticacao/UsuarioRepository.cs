using web2.Config;
using web2.Model.Autenticacao;

namespace web2.Repository.Autenticacao
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();
        public UsuarioEntidade? FindById(long usuNrId)
        {
            return this._contextoDeConexao.Usuarios.Find(usuNrId);
        }

        public UsuarioEntidade? findByUsuTxEmail(string usuTxEmail)
        {
            return this._contextoDeConexao.Usuarios.FirstOrDefault(usu => usu.UsuTxEmail == usuTxEmail);
        }

        public void Save(UsuarioEntidade entidade)
        {
            if (entidade.UsuNrId == 0)
            {
                this._contextoDeConexao.Add(entidade);
            }

            this._contextoDeConexao.SaveChanges();
        }
    }
}
