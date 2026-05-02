namespace Mambo_Express.Models.Dto.UsuarioDto
{
    public class UsuarioResponseDto
    {
        public string Id { get; set; } = default!;
        public string? NomeUsuario { get; set; } 
        public string Email { get; set; } = default!;
        public string? Telefone { get; set; }
        public DateTime DataCriacao { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
        public bool Ativo { get; set; }
    }
}
