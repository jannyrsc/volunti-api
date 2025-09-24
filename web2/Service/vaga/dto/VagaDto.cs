using System.Text.Json.Serialization;
using web2.Model.Vaga;
using web2.Model.Vaga.@enum;

namespace web2.Service.Vaga.Dto
{
    public record VagaDto(
        long VagNrId,
        long EmpNrId,
        long VagNrQuantidade,
        long VagNrQuantidadeInscritos,
        string VagTxTitulo,
        FormacaoEnum VagTxFormacao,
        TipoVagaEnum VagTxTipo,
        ExperienciaEnum VagTxExperiencia,
        ModalidadeEnum VagTxModalidade,
        string VagTxDescricao,
        string VagTxRequisitos,
        int VagNrCargaHoraria,
        DateTime VagDtLimite,
        DateTime VagDtCriacao,
        string CidTxNome,
        long CidNrId,
        string EstTxSigla,
        long EstNrId,
        string EmpTxNome,
        string EmpTxEmail,
        string EmpTxLogradouro,
        string EmpTxNumero,
        string EmpTxTelefone,
        long EmprNrId
    );
}
