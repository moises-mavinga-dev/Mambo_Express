using Api_AgViagem.Models.Entidades;
using Api_AgViagem.Models.Enums;

namespace Api_AgViagem.Models.Dto
{
    public class ReservaDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public Guid DestinoId { get; set; }
        public Destino? Destino { get; set; }
        
        public Guid PacoteId { get; set; }
        public Pacote Pacote { get; set; } = default!;

        public DateTime DataReserva { get; set; } = DateTime.Now;
        public DateTime DataViagem { get; set; }
        public int QuantidadePessoas { get; set; }
        public decimal ValorTotal { get; set; }
        public StatuReserva StatuReserva { get; set; }
        public Pagamento? Pagamento { get; set; }

    }
}  
