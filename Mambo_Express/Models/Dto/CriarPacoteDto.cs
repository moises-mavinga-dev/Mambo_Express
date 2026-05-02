using System.ComponentModel.DataAnnotations;

namespace Mambo_Express.Models.Entidades
{
    public class CriarPacoteDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "O nome no minimo de ter 3 cararter")]
        [MaxLength(40, ErrorMessage = "O nome no maximo de ter 40 carater ")]
        public string NomePacote { get; set; } = default!;
        [Required]
        [MinLength(3, ErrorMessage = "O nome no minimo de ter 3 cararter")]
        [MaxLength(100, ErrorMessage = "O nome no maximo de ter 100 carater ")]
        public string Descricao { get; set; }
        [Required]
        public decimal Preco { get; set; }
        public int Duracao { get; set; }
        public int VagasDisponiveis { get; set; }
        public Guid DestinoId { get; set; }

    }
}
