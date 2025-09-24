namespace web2.Model.Vaga;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using web2.Model.Vaga.@enum;
using web2.Service.vaga.form;

[Table("vagas", Schema ="vaga")]
public class VagaEntidade
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("vag_nr_id")]
    public long vagNrID { get; set; }

    [Column("vag_tx_titulo")]
    public string VagtxTitulo { get; set; }

    [Column("emp_nr_id")]
    public long EmpNrId { get; set; }

    [Column("vag_nr_quantidade_vaga")]
    public int VagNrQuantidade { get; set; }

    [Column("vag_nr_quantidade_inscritos")]
    public int VagNrQuantidadeInscritos { get; set; }

    //[Column("vag_tx_nivel_ensino")]
    //[MaxLength(256)]
    //public NivelEnsinExperiencia VagTxNivelEnsino { get; set; };

    [Column("vag_tx_formacao")]
    [MaxLength(256)]
    public FormacaoEnum VagTxFormacao { get; set; }

    [Column("vag_tx_descricao")]
    [MaxLength(256)]
    public string VagTxDescricao { get; set; } = string.Empty;

    [Column("vag_tx_requisitos")]
    [MaxLength(256)]
    public string VagTxRequisitos { get; set; } = string.Empty;

    [Column("vag_nr_carga_horaria_semanal")]
    public int VagNrCargaHorariaSemanal { get; set; }

    [Column("vaga_dt_limite")]
    public DateTime VagDtLimite { get; set; }

    [Column("vaga_dt_criacao")]
    public DateTime VagDtCriacao { get; set; }

    [Column("vag_tx_modalidade")]
    public ModalidadeEnum VagTxModalidade;

    [Column("vag_tx_experiencia")]
    public ExperienciaEnum VagTxExperiencia;

    [Column("vag_tx_tipo")]
    public TipoVagaEnum VagTxTipo;

    public VagaEntidade(long vagNrID, string vagtxTitulo, long empNrId, int vagNrQuantidade, int vagNrQuantidadeInscritos, FormacaoEnum vagTxFormacao, string vagTxDescricao, string vagTxRequisitos, int vagNrCargaHorariaSemanal, DateTime vagDtLimite, DateTime vagDtCriacao, ModalidadeEnum vagTxModalidade, ExperienciaEnum vagTxExperiencia, TipoVagaEnum vagTxTipo)
    {
        this.vagNrID = vagNrID;
        VagtxTitulo = vagtxTitulo;
        EmpNrId = empNrId;
        VagNrQuantidade = vagNrQuantidade;
        VagNrQuantidadeInscritos = vagNrQuantidadeInscritos;
        VagTxFormacao = vagTxFormacao;
        VagTxDescricao = vagTxDescricao;
        VagTxRequisitos = vagTxRequisitos;
        VagNrCargaHorariaSemanal = vagNrCargaHorariaSemanal;
        VagDtLimite = vagDtLimite;
        VagDtCriacao = vagDtCriacao;
        VagTxModalidade = vagTxModalidade;
        VagTxExperiencia = vagTxExperiencia;
        VagTxTipo = vagTxTipo;
    }

    public VagaEntidade()
    {
    }
}
