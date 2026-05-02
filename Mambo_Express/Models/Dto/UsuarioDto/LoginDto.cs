 using System.ComponentModel.DataAnnotations;

namespace Mambo_Express.Models.Dto.UsuarioDto
{
    public class LoginDto
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Informe o Email")]
        public string Email { get; set; } = default!;
        [Required]
        [StringLength(12, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 12 carecters.")]
        [DataType(DataType.Password)]
        [Display(Name = "Informe a Senha")]
        public string Password { get; set; } = default!;

    }
}

