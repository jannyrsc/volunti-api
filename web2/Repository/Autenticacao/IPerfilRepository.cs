using web2.Model.Autenticacao;
using web2.Model.Autenticacao.Enums;

namespace web2.Repository.Autenticacao
{
    public interface IPerfilRepository
    {
        List<PerfilEntidade> FindAll();
        void Save(PerfilEntidade entidade);
        void SaveAll(List<PerfilEntidade> Perfis);
        PerfilEntidade? FindByPerTxNome(PerfilEnum perTxNome);
        PerfilEntidade? findById(long perNrId);
    }
}
