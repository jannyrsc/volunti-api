using web2.Model.Autenticacao;
using web2.Model.Autenticacao.Enums;
using web2.Repository.Autenticacao;

namespace web2.Config
{
    public class InputDePerfis : IStartupFilter
    {
        private readonly IPerfilRepository _perfilRepository;

        public InputDePerfis(IPerfilRepository perfilRepository)
        {
            this._perfilRepository = perfilRepository;
        }


        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            return app =>
            {
                List<PerfilEntidade> listaPerfilEntidade = this._perfilRepository.FindAll();

                if (!listaPerfilEntidade.Any())
                {
                    foreach (PerfilEnum perfil in Enum.GetValues(typeof(PerfilEnum)))
                    {
                        string descricao = perfil switch
                        {
                            PerfilEnum.Usuario => "Perfil destinado aos candidatos",
                            PerfilEnum.Administrador => "Perfil de administrador",
                            _ => "Perfil desconhecido"
                        };

                        var perfilEntidade = new PerfilEntidade(perfil, descricao);
                        listaPerfilEntidade.Add(perfilEntidade);
                    }
                    this._perfilRepository.SaveAll(listaPerfilEntidade);
                }
                next(app); 
            };
        }

    }
}
