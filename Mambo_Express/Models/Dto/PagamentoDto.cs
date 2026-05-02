namespace Mambo_Express.Models.DTOs.Pagamento
{
    public class PagamentoDto
    {
        public Guid Id { get; set; }
        public Guid ReservaId { get; set; }
        public decimal Valor { get; set; }
        public string MetodoPagamento { get; set; } = string.Empty;
        public DateTime DataPagamento { get; set; }
        public string Status { get; set; } = string.Empty;
        public int StatusCodigo { get; set; }
        public string CodigoTransacao { get; set; } = string.Empty;
        public string StatusDescricao { get; set; } = string.Empty;
    }
}