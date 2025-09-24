using web2.Config;
using web2.Model.Vaga;

namespace web2.Repository.Vaga
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();

        public bool findByEmpTxEmailAndEmpTxRazaoSocialAndEmpTxTelefoneAndEmpTxCnpj(string empTxEmail, string empTxRazaoSocial, 
            string empTxTelefone, string empTxCnpj)
        {
            var query = from empresa
                            in this._contextoDeConexao.Empresas
                        join usuario in this._contextoDeConexao.Usuarios on empresa.EmprNrId equals usuario.UsuNrId
                        where usuario.UsuTxEmail == empTxEmail || empresa.EmpTxRazaoSocial == empTxRazaoSocial
                        || empresa.EmpTxTelefone == empTxTelefone || empresa.EmpTxCnpj == empTxCnpj
                        select empresa;

            return query.Any();
        }

        public EmpresaEntidade? FindById(long emprNrId)
        {
            return this._contextoDeConexao.Empresas.Find(emprNrId);
        }

        public void Save(EmpresaEntidade entidade, long usuNrId)
        {
            if (entidade.EmprNrId == 0)
            {
                entidade.EmprNrId = usuNrId;
                this._contextoDeConexao.Empresas.Add(entidade);
            }
            this._contextoDeConexao.SaveChanges();
            Console.WriteLine();
        }

    }
}
