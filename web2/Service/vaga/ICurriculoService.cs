using web2.Service.vaga.form;

namespace web2.Service.vaga
{
    public interface ICurriculoService
    {
        void CadastrarOuAtualizarCurriculo(CurriculoForm form, long? curNrId);
    }
}
