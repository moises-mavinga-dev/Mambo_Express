using Mambo_Express.Models.Enums;

namespace Mambo_Express.Models.Entidades
{
    public class Pagamento
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ReservaId { get; set; }
        public Reserva Reserva { get; set; } = default!;

        public decimal Valor    { get; set; }
        public string MetodoPagamento { get; set; } = "Cartao";
        public DateTime DataPagamento { get; set; }=DateTime.Now;
        public StatuPagamento Status { get; set; }
        public string CodigoTransacao { get; set; } = Guid.NewGuid().ToString("N").ToUpper();
    }
}
