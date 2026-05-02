using Mambo_Express.Models.Dto.UsuarioDto;
using Mambo_Express.Models.Enums;

namespace Mambo_Express.Models.Dto
{
    public class ReservaResponseDto
    {
        public Guid Id { get; set; } 
        public string? NomeUsuario { get; set; }
        public string? NomePacote { get; set; }
        public string? NomeCidade { get; set; }
        public int QuantidadePessoas { get; set; }
        public decimal ValorTotal { get; set; }
        public DateTime DataReserva { get; set; } = DateTime.Now;
        public DateTime DataViagem { get; set; }
        public string Status { get; set; } = string.Empty;

    }
}
