using Api_AgViagem.Models.DTOs.Pagamento;

namespace Api_AgViagem.Models.Dto
{
    public class ResultadoPagamentoDto
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public PagamentoDto? Pagamento { get; set; }
    }
}
