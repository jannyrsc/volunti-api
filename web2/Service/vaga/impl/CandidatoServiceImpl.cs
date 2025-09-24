using web2.Model.Autenticacao.Enums;
using web2.Model.Autenticacao;
using web2.Model.Vaga;
using web2.Repository.Autenticacao;
using web2.Repository.Vaga;
using web2.Service.vaga.dto;
using web2.Service.vaga.form;
using web2.Repository.Endereco.Cidade;
using web2.Utils;
using web2.Service.Autenticacao.Impl;
using web2.Config.Exceptions;
using web2.Repository;
using web2.Service.Vaga.Dto;

namespace web2.Service.vaga.impl
{
    public class CandidatoServiceImpl :AutenticacaoBase, ICandidatoService
    {
        private readonly ICandidatoRepository _candidatoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly ICidadeRepository _cidadeRepository;
        private readonly IVagaCandidatoRepository _vagaCandidatoRepository;
        private readonly IVagaRepository _vagaRepository;
        public CandidatoServiceImpl(
            ICandidatoRepository candidatoRepository,
            IUsuarioRepository usuarioRepository,
            IPerfilRepository perfilRepository,
            IVagaCandidatoRepository vagaCandidatoRepository,
            IVagaRepository vagaRepository,
            ICidadeRepository cidadeRepository,
            IHttpContextAccessor httpContextAccessor)
            : base(usuarioRepository, httpContextAccessor)
        {
            _candidatoRepository = candidatoRepository;
            _usuarioRepository = usuarioRepository;
            _perfilRepository = perfilRepository;
            _cidadeRepository = cidadeRepository;
            _vagaCandidatoRepository = vagaCandidatoRepository;
            _vagaRepository = vagaRepository;
        }

        public CandidatoDto BuscarCandidatoPorId(long canNrId)
        {
            throw new NotImplementedException();
        }

        public List<VagaDto> buscarVagas()
        {
            var canNrId = this.BuscarUsuarioAutenticado().UsuNrId;
            return this._vagaRepository.listarVagasDoUsuario(canNrId);
        }

        public void CadastrarOuAtualizarCandidato(CandidatoForm form, long? canNrId)
        {

            var isCpfValido = TextHelper.ValidarCpf(TextHelper.ManterApenasNumeros(form.CanTxCpf));

            if (!isCpfValido)
            {
                throw new ViolacaoDeRegraException("Cpf inválido.");
            }

            if (!canNrId.HasValue)
            {
                var existsCandidatoComDados =
                     this._candidatoRepository.existsByCanTxEmailAndCanTxCpf(form.CanTxEmail, form.CanTxCpf);

                if (existsCandidatoComDados)
                {
                    throw new ViolacaoDeRegraException("Já há um candidato cadastrado com esses dados.");
                }
            }
            else
            {
                var canNrIdAutenticado = this.BuscarUsuarioAutenticado().UsuNrId;
                if (canNrIdAutenticado != canNrId)
                {
                    throw new ViolacaoDeRegraException("Candidato com identificador diferente do autenticado");
                }
            }

                var cidadeEntidade = this._cidadeRepository.FindById(form.CidNrId) ?? throw new InvalidOperationException("Cidade não encontrada.");

            CandidatoEntidade candidatoEntidade = canNrId.HasValue ? this._candidatoRepository.FindById(canNrId.Value) ??
                throw new InvalidOperationException("Empresa não encontrada.") : new CandidatoEntidade();

            UsuarioEntidade usuario = this._usuarioRepository.findByUsuTxEmail(form.CanTxEmail) ?? new UsuarioEntidade();

            usuario.UsuTxNome = form.CanTxNome;
            usuario.UsuTxEmail = form.CanTxEmail;
            usuario.UsuTxSenha = BCrypt.Net.BCrypt.HashPassword(form.CanTxSenha);

            if (usuario.UsuNrId == 0)
            {
                PerfilEntidade? perfil = this._perfilRepository.FindByPerTxNome(PerfilEnum.Usuario);

                if (perfil == null)
                {
                    throw new InvalidOperationException("Perfil não encontrado.");
                }
                usuario.PerNrId = perfil.PerNrId;
            }

            this._usuarioRepository.Save(usuario);

            candidatoEntidade.CidNrId = cidadeEntidade.CidNrId;
            candidatoEntidade.CanTxCpf = form.CanTxCpf;
            candidatoEntidade.CanTxCelular = form.CanTxCelular;
            candidatoEntidade.CanTxRua = form.CanTxRua;
            candidatoEntidade.CanTxCep = TextHelper.ManterApenasNumeros(form.CanTxCep);
            candidatoEntidade.CanTxLogradouro = form.CanTxLogradouro;

            this._candidatoRepository.Save(candidatoEntidade, usuario.UsuNrId);
        }

        public void DesistirDeUmaVaga(long vagNrId)
        {
            var canNrId = this.BuscarUsuarioAutenticado().UsuNrId;

            var vagaCandidato = this._vagaCandidatoRepository.FindByVagNrIdAndCanNrId(vagNrId, canNrId) ??
                throw new RecursoNaoEncontradoException("Inscrição não encontrada");

            vagaCandidato.vacBlAtiva = false;
            this._vagaCandidatoRepository.Save(vagaCandidato);   
        }

        public void InscreverEmUmaVaga(long vagNrId)
        {
            var vaga = _vagaRepository.FindById(vagNrId) ?? throw new RecursoNaoEncontradoException("Vaga não encontrado");

            var canNrId = this.BuscarUsuarioAutenticado().UsuNrId;
            CandidatoEntidade candidato = _candidatoRepository.FindById(canNrId) ??
                    throw new RecursoNaoEncontradoException("Currículo não encontrado.");


            if (this._vagaCandidatoRepository.FindByVagNrIdAndCanNrId(vagNrId, canNrId) != null)
                throw new ViolacaoDeRegraException("Candidato já está inscrito na vaga");

            if (candidato.CurNrID == null)
            {
                throw new ViolacaoDeRegraException("Para se candidatar em uma vaga, você precisa ter um currículo");
            }

            VagaCandidatoEntidade vagaCandidato = new VagaCandidatoEntidade();

            vagaCandidato.VagNrID = vagNrId;
            vagaCandidato.CanNrID = canNrId;
            vagaCandidato.vacBlAtiva = true;
            vaga.VagNrQuantidadeInscritos = vaga.VagNrQuantidadeInscritos+1;
            this._vagaRepository.Save(vaga);
            this._vagaCandidatoRepository.Save(vagaCandidato);
        }
    }
}
