using Mambo_Express.Models.Enums;

namespace Mambo_Express.Models.Dto
{
    public class AtualizarReservaDto
    {
        public string UsuarioId { get; set; }
        public Guid PacoteId { get; set; }
        public DateTime DataReserva { get; set; }= DateTime.Now;
        public DateTime DataViagem { get; set; }
        public StatuReserva StatuReserva { get; set; }
    }
}
