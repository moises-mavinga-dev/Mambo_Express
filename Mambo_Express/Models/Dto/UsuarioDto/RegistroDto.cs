using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Mambo_Express.Models.Dto.UsuarioDto
{
    public class RegistroDto
    {

        [Required]
        [MaxLength(60, ErrorMessage ="O nome deve ter no maximo 60 caracters")]
        [Display(Name = "Informe o Nome")]
        public string? NomeUsuario { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Informe o Email")]
        public string Email { get; set; } = default!;
        
        [Required]
        [StringLength(12, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 12 carecters.")]
        [DataType(DataType.Password)]
        [Display(Name = "Informe a Senha")]
        public string Password { get; set; } = default!;
       // public string? Contato { get; set; }
        public string[] Role { get; set; } // Cliente, Agente, Admin
    }
}
