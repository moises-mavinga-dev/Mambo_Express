using Api_AgViagem.Models.Enums;

namespace Api_AgViagem.Models.Entidades
{
    public class CriarReservaDto
    {
        public string? NomeUsuario { get; set; }
        public string? NomePacote { get; set; }
        public int QuantidadePessoas { get; set; }
        public DateTime DataReserva { get; set; } = DateTime.Now;
        public DateTime DataViagem { get; set; }
       // public StatuReserva StatuReserva { get; set; }
    }
}
