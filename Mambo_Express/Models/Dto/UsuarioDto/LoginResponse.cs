namespace Mambo_Express.Models.Dto.UsuarioDto
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = default!;
        public UsuarioResponseDto Usuario { get; set; } = default!;
        public DateTime Expiration { get; set; }
    }
}
