using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web2.Model.Vaga
{
    [Table("empresas", Schema ="vaga")]
    public class EmpresaEntidade
    {
        [Key]
        [Column("emp_nr_id")]
        public long EmprNrId { get; set; }

        [Column("cid_nr_id")]
        public long CidNrId { get; set; }

        [Column("emp_tx_cnpj")]
        public string EmpTxCnpj { get; set; } = string.Empty;

        [Column("emp_tx_razao_social")]
        public string EmpTxRazaoSocial { get; set; } = string.Empty;

        [Column("emp_tx_telefone")]
        public string EmpTxTelefone { get; set; } = string.Empty;

        [Column("emp_tx_numero")]
        public string EmpTxNumero { get; set; } = string.Empty;

        [Column("emp_tx_rua")]
        public string EmpTxRua { get; set; } = string.Empty;

        [Column("emp_tx_cep")]
        public string EmpTxCep { get; set; } = string.Empty;

        [Column("emp_tx_logradouro")]
        public string EmpTxLogradouro { get; set; } = string.Empty;
    }
}
