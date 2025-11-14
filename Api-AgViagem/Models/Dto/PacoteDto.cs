using Api_AgViagem.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api_AgViagem.Models.Dto
{
    public class PacoteDto
    {
        public Guid Id { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "O nome no minimo de ter 3 cararter")]
        [MaxLength(40, ErrorMessage = "O nome no maximo de ter 40 carater ")]
        public string NomePacote { get; set; } = default!;
        [Required]
        [MinLength(3, ErrorMessage = "O nome no minimo de ter 3 cararter")]
        [MaxLength(100, ErrorMessage = "O nome no maximo de ter 100 carater ")]
        public string Descricao { get; set; }
       
        public decimal Preco { get; set; }
        public int Duracao { get; set; }
        public int VagasDisponiveis { get; set; }
        public Guid DestinoId { get; set; }
        public Destino Destino { get; set; } = default!;
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
