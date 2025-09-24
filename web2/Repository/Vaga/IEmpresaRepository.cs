using web2.Model.Vaga;

namespace web2.Repository.Vaga
{
    public interface IEmpresaRepository
    {
        void Save(EmpresaEntidade entidade, long usuNrId);
        EmpresaEntidade? FindById(long empNrId);
        bool findByEmpTxEmailAndEmpTxRazaoSocialAndEmpTxTelefoneAndEmpTxCnpj(string empTxEmail,
            string empTxRazaoSocial, string empTxTelefone, string empTxCnpj);
    }
}
