using Microsoft.AspNetCore.Mvc.RazorPages;
using web2.Config;
using web2.Model.Vaga;
using web2.Service.vaga.form;
using web2.Service.Vaga.Dto;

namespace web2.Repository.Vaga
{
    public class VagaRepository : IVagaRepository
    {
        private readonly ContextoDeConexao _contextoDeConexao = new ContextoDeConexao();

        public VagaEntidade? FindById(long vagNrId)
        {
           return this._contextoDeConexao.Vagas.Find(vagNrId);
        }

        public PageResponse<VagaDto> Listar(int page, int size, VagaFiltro filtro)
        {
            var vagas = (from vaga in this._contextoDeConexao.Vagas
                         join empresa in this._contextoDeConexao.Empresas on vaga.EmpNrId equals empresa.EmprNrId
                         join cidade in this._contextoDeConexao.Cidades on empresa.CidNrId equals cidade.CidNrId
                         join estado in this._contextoDeConexao.Estados on cidade.EstNrId equals estado.EstNrId
                         join usuario in this._contextoDeConexao.Usuarios on empresa.EmprNrId equals usuario.UsuNrId
                         where
                            (filtro.EstNrId == null || cidade.EstNrId == filtro.EstNrId)
                         && (filtro.CidNrId == null || cidade.CidNrId == filtro.CidNrId)
                         && (
                                (!filtro.VagBlPresencial && !filtro.VagBlRemoto && !filtro.VagBlHibrido) ||
                                 (filtro.VagBlRemoto && vaga.VagTxModalidade == ModalidadeEnum.Remoto) ||
                                 (filtro.VagBlPresencial && vaga.VagTxModalidade == ModalidadeEnum.Presencial) ||
                                 (filtro.VagBlHibrido && vaga.VagTxModalidade == ModalidadeEnum.Hibrido)
                            )
                        && (filtro.VagTxTipo == null || vaga.VagTxTipo == filtro.VagTxTipo)
                        && (filtro.VagTxExperiencia == null || vaga.VagTxExperiencia == filtro.VagTxExperiencia)
                        select new VagaDto(
                             vaga.vagNrID,
                             empresa.EmprNrId,
                             vaga.VagNrQuantidade,
                             vaga.VagNrQuantidadeInscritos,
                             vaga.VagtxTitulo,
                             //vaga.VagTxNivelEnsino,
                             vaga.VagTxFormacao,
                             vaga.VagTxTipo,
                             vaga.VagTxExperiencia,
                             vaga.VagTxModalidade,
                             vaga.VagTxDescricao,
                             vaga.VagTxRequisitos,
                             vaga.VagNrCargaHorariaSemanal,
                             vaga.VagDtLimite,
                             vaga.VagDtCriacao,
                             cidade.CidTxNome,
                             cidade.CidNrId,
                             estado.EstTxSigla,
                             estado.EstNrId,
                             usuario.UsuTxNome,
                             usuario.UsuTxEmail,
                             empresa.EmpTxLogradouro,
                             empresa.EmpTxNumero,
                             empresa.EmpTxTelefone,
                             empresa.EmprNrId
                             )
                         ).Skip(size * page)
                          .Take(size)
                          .ToList();
            var totalElementos = this._contextoDeConexao.Vagas.Count();
            var pagedVagas = new PageResponse<VagaDto>(page, size, totalElementos, vagas);
            return pagedVagas;
        }

        public List<VagaEntidade> listarVagasDaEmpresa(long empNrId)
        {
            return this._contextoDeConexao.Vagas.Where(vaga => vaga.EmpNrId == empNrId).ToList();
        }

        public List<VagaDto> listarVagasDoUsuario(long canNrId)
        {
            return (from vaga in this._contextoDeConexao.Vagas
                         join empresa in this._contextoDeConexao.Empresas on vaga.EmpNrId equals empresa.EmprNrId
                         join cidade in this._contextoDeConexao.Cidades on empresa.CidNrId equals cidade.CidNrId
                         join estado in this._contextoDeConexao.Estados on cidade.EstNrId equals estado.EstNrId
                         join usuario in this._contextoDeConexao.Usuarios on empresa.EmprNrId equals usuario.UsuNrId
                         join vagaCandidato in this._contextoDeConexao.VagasCandidatos on vaga.vagNrID equals vagaCandidato.VagNrID
                         where vagaCandidato.CanNrID == canNrId
                         select new VagaDto(
                              vaga.vagNrID,
                              empresa.EmprNrId,
                              vaga.VagNrQuantidade,
                              vaga.VagNrQuantidadeInscritos,
                              vaga.VagtxTitulo,
                              vaga.VagTxFormacao,
                              vaga.VagTxTipo,
                              vaga.VagTxExperiencia,
                              vaga.VagTxModalidade,
                              vaga.VagTxDescricao,
                              vaga.VagTxRequisitos,
                              vaga.VagNrCargaHorariaSemanal,
                              vaga.VagDtLimite,
                              vaga.VagDtCriacao,
                              cidade.CidTxNome,
                              cidade.CidNrId,
                              estado.EstTxSigla,
                              estado.EstNrId,
                              usuario.UsuTxNome,
                              usuario.UsuTxEmail,
                              empresa.EmpTxLogradouro,
                              empresa.EmpTxNumero,
                              empresa.EmpTxTelefone,
                              empresa.EmprNrId
                              )
                ).ToList();
        }

        public void Save(VagaEntidade entidade)
        {
            if (entidade.vagNrID == 0)
            {
                _contextoDeConexao.Vagas.Add(entidade);
            }
            _contextoDeConexao.SaveChanges();
        }
    }
}
