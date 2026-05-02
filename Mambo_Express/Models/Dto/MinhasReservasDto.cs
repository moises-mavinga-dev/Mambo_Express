using Mambo_Express.Models.Entidades;
using Mambo_Express.Models.Enums;

public class MinhasReservasDto
{
    public Guid Id { get; set; }
    public string NomePacote { get; set; } = default!;
    public string NomeCidade { get; set; } = default!;
    public DateTime DataReserva { get; set; }
    public DateTime DataViagem { get; set; }
    public int QuantidadePessoas { get; set; }
    public decimal ValorTotal { get; set; }
    public StatuReserva StatuReserva { get; set; }
    public StatuPagamento StatuPagamento { get; set; }
    public bool PagamentoConfirmado { get; set; }
   public Pagamento? Pagamento { get; set; }
}