using web2.Config.Exceptions;
using web2.Model.Vaga;
using web2.Repository.Autenticacao;
using web2.Repository.Vaga;
using web2.Service.Autenticacao.Impl;
using web2.Service.vaga.form;

namespace web2.Service.vaga.impl
{
    public class CurriculoServiceImpl : AutenticacaoBase, ICurriculoService 
    {
        private readonly ICurriculoRepository _curriculoRepository;
        private readonly ICandidatoRepository _candidatoRepository;
        public CurriculoServiceImpl(ICurriculoRepository curriculoRepository, 
            ICandidatoRepository candidatoRepository,
            IUsuarioRepository usuarioRepository, IHttpContextAccessor httpContextAccessor) : base(usuarioRepository, httpContextAccessor)
        {
            _curriculoRepository = curriculoRepository;
            _candidatoRepository = candidatoRepository;
        }

        public void CadastrarOuAtualizarCurriculo(CurriculoForm form, long? curNrId)
        {
            var usuNrId =this.BuscarUsuarioAutenticado().UsuNrId;

            CurriculoEntidade curriculo = curNrId.HasValue ? _curriculoRepository.FindById(curNrId.Value) ??
                throw new RecursoNaoEncontradoException("Currículo não encontrado.") : new CurriculoEntidade();

            curriculo.CurTxDescricao = form.CurTxDescricao;
            curriculo.CurTxPortfolio = form.CurTxPortfolio;
            curriculo.CurTxMotivacao = form.CurTxMotivacao;
            curriculo.CurTxNivelEnsino = form.CurTxNivelEnsino;
            curriculo.CurTxCursoFormacao = form.CurTxCursoFormacao;
            curriculo.CurTxIdiomas = form.CurTxIdiomas;

           

            CandidatoEntidade candidato = _candidatoRepository.FindById(usuNrId) ??
                     throw new RecursoNaoEncontradoException("Candidato não encontrado.");
            if (curNrId.HasValue && curriculo.CurNrId != curNrId)
            {
                throw new ViolacaoDeRegraException("O candidato só deve alterar seu próprio currículo");
            }

            if (candidato.CurNrID != null && !curNrId.HasValue)
                throw new ViolacaoDeRegraException("Candidato já possui um currículo cadastrado");

            this._curriculoRepository.Save(curriculo);
            candidato.CurNrID = curriculo.CurNrId;
            this._candidatoRepository.Save(candidato, usuNrId);
            this._curriculoRepository.Save(curriculo);
        }
    }
}
