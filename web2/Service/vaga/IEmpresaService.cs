using web2.Service.vaga.form;

namespace web2.Service.vaga
{
    public interface IEmpresaService
    {
        void CadastrarEmpresaOuAtualizar(EmpresaForm form, long? empNrId);
    }
}
