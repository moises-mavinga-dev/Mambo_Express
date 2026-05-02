using System.ComponentModel.DataAnnotations;

namespace Mambo_Express.Models.Dto.UsuarioDto
{
    public class AlterarSenhaDto
    {
        [Required(ErrorMessage = "Senha atual é obrigatória")]
        public string SenhaAtual { get; set; } = default!;

        [Required(ErrorMessage = "Nova senha é obrigatória")]
        [StringLength(12, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 12 caracteres")]
        [DataType(DataType.Password)]
        public string NovaSenha { get; set; } = default!;

        [Required(ErrorMessage = "Confirmação de senha é obrigatória")]
        [Compare("NovaSenha", ErrorMessage = "As senhas não coincidem")]
        [DataType(DataType.Password)]
        public string ConfirmarSenha { get; set; } = default!;
    }
}

