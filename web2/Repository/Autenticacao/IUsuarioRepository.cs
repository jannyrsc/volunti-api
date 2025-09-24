using web2.Model.Autenticacao;
using web2.Model.Vaga;

namespace web2.Repository.Autenticacao
{
    public interface IUsuarioRepository
    {
        void Save(UsuarioEntidade entidade);
        UsuarioEntidade? FindById(long vagNrId);
        UsuarioEntidade? findByUsuTxEmail(string usuTxEmail);
    }
}
