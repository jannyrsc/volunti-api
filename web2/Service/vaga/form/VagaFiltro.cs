using web2.Model.Vaga;
using web2.Model.Vaga.@enum;

namespace web2.Service.vaga.form
{
    public record VagaFiltro(
      long? CidNrId,
      long? EstNrId,
      bool VagBlRemoto,
      bool VagBlPresencial,
      bool VagBlHibrido,
      TipoVagaEnum? VagTxTipo,
      ExperienciaEnum? VagTxExperiencia
     )
    {
    }
}
