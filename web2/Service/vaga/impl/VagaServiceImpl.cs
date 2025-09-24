using Microsoft.EntityFrameworkCore.Storage;
using web2.Config;
using web2.Config.Exceptions;
using web2.Model.Vaga;
using web2.Repository;
using web2.Repository.Autenticacao;
using web2.Repository.Vaga;
using web2.Service.Autenticacao.Impl;
using web2.Service.vaga.form;
using web2.Service.Vaga.Dto;

namespace web2.Service.vaga.impl
{
    public class VagaServiceImpl : AutenticacaoBase
    {

        private readonly IVagaRepository _vagaRepository;

        public VagaServiceImpl(IVagaRepository vagaRepository, IUsuarioRepository usuarioRepository, IHttpContextAccessor httpContextAccessor)
       : base(usuarioRepository, httpContextAccessor)  // Chama o construtor da classe base (AutenticacaoBase)
        {
            _vagaRepository = vagaRepository;
        }

        public void CriarOuAtualizarVaga(VagaForm form, long? vagNrId)
        {
             VagaEntidade entidade = vagNrId.HasValue ? _vagaRepository.FindById(vagNrId.Value) ??
                throw new RecursoNaoEncontradoException("Vaga não encontrada.") : new VagaEntidade();

            entidade.VagNrQuantidade = form.VagNrQuantidade;
            //entidade.VagTxNivelEnsino = form.VagTxNivelEnsino;
            entidade.VagTxFormacao = form.VagTxFormacao.Value!;
            entidade.VagTxDescricao = form.VagTxDescricao;
            entidade.VagTxRequisitos = form.VagTxRequisitos;
            entidade.VagNrCargaHorariaSemanal = form.VagNrCargaHorariaSemanal;
            entidade.VagDtLimite = form.VagaDtLimite.GetValueOrDefault().ToUniversalTime();
            entidade.VagDtCriacao = DateTime.Now.Date.ToUniversalTime();
            entidade.EmpNrId = this.BuscarUsuarioAutenticado().UsuNrId;
            entidade.VagtxTitulo = form.VagTxTitulo;
            entidade.VagTxModalidade = form.VagTxModalidade.Value!;
            entidade.VagTxTipo = form.VagTxTipo.Value!;
            entidade.VagTxExperiencia = form.VagTxExperiencia.Value!;
            _vagaRepository.Save(entidade);
        }

        public PageResponse<VagaDto> Listar(int page, int size, VagaFiltro filtro)
        {
            return this._vagaRepository.Listar(page, size, filtro);
        }

        public VagaEntidade buscarPorId(long vagNrId)
        {
            return this._vagaRepository.FindById(vagNrId)?? throw new RecursoNaoEncontradoException("Vaga não encontrada");
        }

    }
}
