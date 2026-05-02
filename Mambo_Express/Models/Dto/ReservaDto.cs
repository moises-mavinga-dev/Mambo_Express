using Mambo_Express.Models.Dto;

public class ReservaDto
{
    public Guid Id { get; set; }
    public string UsuarioId { get; set; }

    public Guid PacoteId { get; set; }
    public PacoteReservaDto Pacote { get; set; }

    public DateTime DataReserva { get; set; }
    public DateTime DataViagem { get; set; }
    public int QuantidadePessoas { get; set; }
    public decimal ValorTotal { get; set; }

    public string StatuReserva { get; set; }

    // Informação simples de pagamento (sem entidade)
    public bool PagamentoConfirmado { get; set; }
}
