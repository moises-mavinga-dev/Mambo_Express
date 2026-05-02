using Mambo_Express.Models.DTOs.Pagamento;

namespace Mambo_Express.Models.Dto
{
    public class ResultadoPagamentoDto
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public PagamentoDto? Pagamento { get; set; }
    }
}
