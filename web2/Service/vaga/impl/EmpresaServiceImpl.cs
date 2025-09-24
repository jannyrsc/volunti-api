using web2.Config.Exceptions;
using web2.Model.Autenticacao;
using web2.Model.Autenticacao.Enums;
using web2.Model.Vaga;
using web2.Repository.Autenticacao;
using web2.Repository.Endereco.Cidade;
using web2.Repository.Vaga;
using web2.Service.vaga.form;

namespace web2.Service.vaga.impl
{
    public class EmpresaServiceImpl : IEmpresaService
    {
        private readonly IEmpresaRepository _empresaRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly ICidadeRepository _cidadeRepository;

        public EmpresaServiceImpl(IEmpresaRepository empresaRepository, IUsuarioRepository usuarioRepository, IPerfilRepository perfilRepository, ICidadeRepository cidadeRepository)
        {
            _empresaRepository = empresaRepository;
            _usuarioRepository = usuarioRepository;
            _perfilRepository = perfilRepository;
            _cidadeRepository = cidadeRepository;
        }

        public void CadastrarEmpresaOuAtualizar(EmpresaForm form, long? empNrId)
        {

            if (!empNrId.HasValue)
            {
               var existsEmpresaComDados =
                    this._empresaRepository.findByEmpTxEmailAndEmpTxRazaoSocialAndEmpTxTelefoneAndEmpTxCnpj(form.EmpTxEmail, form.EmpTxRazaoSocial,
                    form.EmpTxTelefone, form.EmpTxCnpj);

                if (existsEmpresaComDados)
                {
                    throw new ViolacaoDeRegraException("Já há uma empresa cadastrada com esses dados.");
                }
            }
            else
            {
                //todo : verificar se ids batem que nem em candidatos.
            }

                var cidadeEntidade = this._cidadeRepository.FindById(form.CidNrId) ?? throw new RecursoNaoEncontradoException("Cidade não encontrada.");

            EmpresaEntidade empresaEntidade = empNrId.HasValue ? this._empresaRepository.FindById(empNrId.Value) ??
                throw new RecursoNaoEncontradoException("Empresa não encontrada.") : new EmpresaEntidade();

            UsuarioEntidade usuario = this._usuarioRepository.findByUsuTxEmail(form.EmpTxEmail) ?? new UsuarioEntidade();

            usuario.UsuTxNome = form.EmpTxRazaoSocial;
            usuario.UsuTxEmail = form.EmpTxEmail;
            usuario.UsuTxSenha = BCrypt.Net.BCrypt.HashPassword(form.empTxSenha);

            if (usuario.UsuNrId == 0)
            {
                PerfilEntidade? perfil = this._perfilRepository.FindByPerTxNome(PerfilEnum.Administrador);

                if (perfil == null)
                {
                    throw new RecursoNaoEncontradoException("Perfil não encontrado.");
                }
                usuario.PerNrId = perfil.PerNrId;
            }

            this._usuarioRepository.Save(usuario);

            empresaEntidade.CidNrId = cidadeEntidade.CidNrId;
            empresaEntidade.EmpTxCnpj = form.EmpTxCnpj;
            empresaEntidade.EmpTxRazaoSocial = form.EmpTxRazaoSocial;
            empresaEntidade.EmpTxTelefone = form.EmpTxTelefone;
            empresaEntidade.EmpTxNumero = form.EmpTxNumero;
            empresaEntidade.EmpTxRua = form.EmpTxRua;
            empresaEntidade.EmpTxCep = form.EmpTxCep;
            empresaEntidade.EmpTxLogradouro = form.EmpTxLogradouro;

            this._empresaRepository.Save(empresaEntidade, usuario.UsuNrId);
        }
    }
}
