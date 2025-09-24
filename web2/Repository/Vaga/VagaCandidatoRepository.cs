using Microsoft.EntityFrameworkCore;
using web2.Config;
using web2.Model.Vaga;

namespace web2.Repository.Vaga
{
    public class VagaCandidatoRepository : IVagaCandidatoRepository
    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();

        public VagaCandidatoEntidade? FindByVagNrIdAndCanNrId(long vagNrId, long canNrId)
        {
            return _contextoDeConexao.VagasCandidatos
         .AsNoTracking() // Melhor para performance se não for necessária a rastreabilidade
         .SingleOrDefault(vac => vac.VagNrID == vagNrId && vac.CanNrID == canNrId);
        }

        public void Save(VagaCandidatoEntidade entidade)
        {
            if (entidade.VacNrID == 0)
            {
                this._contextoDeConexao.VagasCandidatos.Add(entidade);
            }
            this._contextoDeConexao.SaveChanges();
        }
    }
}
