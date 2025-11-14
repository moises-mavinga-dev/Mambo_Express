using Api_AgViagem.Models.Dto.UsuarioDto;

namespace Api_AgViagem.Models.Dto
{
    public class ReservaResponseDto
    {
        public Guid Id { get; set; } 
        public string? NomeUsuario { get; set; }
        public string? NomePacote { get; set; }
        public int QuantidadePessoas { get; set; }
        public DateTime DataReserva { get; set; } = DateTime.Now;
        public DateTime DataViagem { get; set; }

    }
}
