using Mambo_Express.Models.Enums;

namespace Mambo_Express.Models.Entidades
{
  
public class CriarReservaDto {
        public string NomeUsuario { get; set; } = default!; 
        public string NomePacote { get; set; } = default!;
        public string NomeCidade { get; set; } = default!;
        public int QuantidadePessoas { get; set; }
        public DateTime DataViagem { get; set; } }
}
