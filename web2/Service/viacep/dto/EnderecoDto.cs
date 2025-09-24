using web2.Utils;

namespace web2.Service.viacep.dto
{
    public class EnderecoDto
    {
        public string? EndTxCep { get; set; }
        public string? EndTxLogradouro { get; set; }
        public string? EndTxComplemento { get; set; }
        public string? EndTxBairro { get; set; }
        public string cidTxNome { get; set; }
        public string estTxNome { get; set; }
        public long cidNrId { get; set; }
        public long estNrId { get; set; }

        public EnderecoDto(ViaCepDto dto, long cidNrId, long estNrId, string cidTxNome)
        {
            this.EndTxCep = TextHelper.ManterApenasNumeros(dto.Cep);
            this.EndTxLogradouro = dto.Logradouro;
            this.EndTxComplemento = dto.Complemento;
            this.EndTxBairro = dto.Bairro;
            this.cidTxNome = cidTxNome;
            this.estTxNome = dto.Estado;
            this.cidNrId = cidNrId;
            this.estNrId = estNrId;
        }
    }
}
