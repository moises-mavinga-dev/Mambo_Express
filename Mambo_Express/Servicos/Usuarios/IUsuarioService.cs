using Mambo_Express.Models.Dto.UsuarioDto;
using Mambo_Express.Models.Entidades;
using Microsoft.AspNetCore.Identity;

namespace Mambo_Express.Services.Interfaces
{
    public interface IUsuarioService
    {
        // Autenticação - MUDANÇA: Retorna LoginResponseDto
        Task<LoginResponseDto> RegistrarUsuarioAsync(RegistroDto registroDto);
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
        Task<bool> LogoutAsync(string userId);

        // Gestão de Usuários - MUDANÇA: Retorna UsuarioResponseDto
        Task<IEnumerable<UsuarioResponseDto>> ObterTodosUsuariosAsync();
        Task<UsuarioResponseDto> ObterUsuarioPorIdAsync(string id);
        Task<UsuarioResponseDto> ObterUsuarioPorEmailAsync(string email);
        Task<bool> AtualizarUsuarioAsync(string id, AtualizarUsuarioDto dto);
        Task<bool> DeletarUsuarioAsync(string id);

        // Gestão de Roles
        Task<bool> AtribuirRoleAsync(string userId, string role);
        Task<bool> RemoverRoleAsync(string userId, string role);
        Task<IEnumerable<string>> ObterRolesUsuarioAsync(string userId);
        Task<IEnumerable<UsuarioResponseDto>> ObterUsuariosPorRoleAsync(string role);

        // Funcionalidades específicas por tipo
        Task<IEnumerable<UsuarioResponseDto>> ObterClientesAsync();
        Task<IEnumerable<UsuarioResponseDto>> ObterAgentesAsync();
        Task<IEnumerable<UsuarioResponseDto>> ObterAdministradoresAsync();

        // Validações
        Task<bool> ValidarPermissaoAsync(string userId, string acao);
        Task<bool> UsuarioExisteAsync(string email);

        // ✅ NOVO: Alterar Senha
        Task<bool> AlterarSenhaAsync(string userId, AlterarSenhaDto dto);
    }
}