using web2.Config;
using web2.Model.Vaga;

namespace web2.Repository.Vaga
{
    public class CandidatoRepository : ICandidatoRepository
    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();
        public bool existsByCanTxEmailAndCanTxCpf(string canTxEmail, string canTxCpf)
        {
            var query = from candidato
                            in this._contextoDeConexao.Candidatos
                        join usuario in this._contextoDeConexao.Usuarios on candidato.CanNrId equals usuario.UsuNrId
                        where usuario.UsuTxEmail == canTxEmail || candidato.CanTxCpf == canTxCpf
                        select candidato;
            return query.Any();
        }

        public CandidatoEntidade? FindById(long canNrId)
        {
            return this._contextoDeConexao.Candidatos.Find(canNrId);
        }

        public void Save(CandidatoEntidade entidade, long usuNrId)
        {
            if(entidade.CanNrId == 0)
            {
                entidade.CanNrId = usuNrId;
                this._contextoDeConexao.Candidatos.Add(entidade);
            }
            this._contextoDeConexao.SaveChanges();
        }
    }
}
