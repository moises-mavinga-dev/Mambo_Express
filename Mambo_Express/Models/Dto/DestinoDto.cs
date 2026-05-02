using Mambo_Express.Models.Entidades;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Mambo_Express.Models.Dto
{
    public class DestinoDto
    {
        public Guid Id { get; set; } 
        [Required]
        [MinLength(3, ErrorMessage ="O nome no minimo de ter 3 cararter")]
        [MaxLength(60,ErrorMessage ="O nome no maximo de ter 60 carater ")]
        public string NomeCidade { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "O nome no minimo de ter 3 cararter")]
        [MaxLength(30, ErrorMessage = "O nome no maximo de ter 30 carater ")]
        public string Pais { get; set; }
       
        public string? Descricao { get; set; }
        public string? Imagem { get; set; }
        [JsonIgnore]
        public ICollection<Pacote> Pacotes { get; set; } = new List<Pacote>();
    }
}
