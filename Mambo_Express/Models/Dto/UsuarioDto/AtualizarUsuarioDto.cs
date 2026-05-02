using System.ComponentModel.DataAnnotations;

namespace Mambo_Express.Models.Dto.UsuarioDto
{
    public class AtualizarUsuarioDto
    {
        [MinLength(3, ErrorMessage = "O nome no mínimo deve ter 3 caracteres")]
        [MaxLength(60, ErrorMessage = "O nome no máximo deve ter 60 caracteres")]
        public string? NomeUsuario { get; set; }

        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        public string? Telefone { get; set; }
    }
}
