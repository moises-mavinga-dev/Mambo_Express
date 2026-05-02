using Mambo_Express.Models.Dto;
using Mambo_Express.Models.Dto.UsuarioDto;
using Mambo_Express.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Mambo_Express.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroDto registroDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _usuarioService.RegistrarUsuarioAsync(registroDto);
            return Ok(resultado);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _usuarioService.LoginAsync(loginDto);
            return Ok(resultado);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var sucesso = await _usuarioService.LogoutAsync(userId!);

            return Ok(new { sucesso, mensagem = sucesso ? "Logout realizado com sucesso" : "Erro ao fazer logout" });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ObterTodosUsuarios()
        {
            var usuarios = await _usuarioService.ObterTodosUsuariosAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ObterUsuarioPorId(string id)
        {
            var usuarioLogado = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var ehAdmin = User.IsInRole("Admin");

            // Usuário só pode ver seus próprios dados, exceto Admin
            if (usuarioLogado != id && !ehAdmin)
                return Forbid("Acesso negado.");

            var resultado = await _usuarioService.ObterUsuarioPorIdAsync(id);
            return Ok(resultado);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> AtualizarUsuario(string id, [FromBody] AtualizarUsuarioDto dto)
        {
            var usuarioLogado = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var ehAdmin = User.IsInRole("Admin");

            // Usuário só pode atualizar seus próprios dados, exceto Admin
            if (usuarioLogado != id && !ehAdmin)
                return Forbid("Acesso negado.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sucesso = await _usuarioService.AtualizarUsuarioAsync(id, dto);
            return Ok(new { sucesso, mensagem = sucesso ? "Usuário atualizado com sucesso" : "Erro ao atualizar usuário" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletarUsuario(string id)
        {
            var sucesso = await _usuarioService.DeletarUsuarioAsync(id);
            return Ok(new { sucesso, mensagem = sucesso ? "Usuário deletado com sucesso" : "Erro ao deletar usuário" });
        }

        [HttpPost("{id}/atribuir-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AtribuirRole(string id, [FromBody] string role)
        {
            var sucesso = await _usuarioService.AtribuirRoleAsync(id, role);
            return Ok(new { sucesso, mensagem = sucesso ? "Role atribuída com sucesso" : "Erro ao atribuir role" });
        }

        [HttpDelete("{id}/remover-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoverRole(string id, [FromBody] string role)
        {
            var sucesso = await _usuarioService.RemoverRoleAsync(id, role);
            return Ok(new { sucesso, mensagem = sucesso ? "Role removida com sucesso" : "Erro ao remover role" });
        }

        [HttpGet("clientes")]
        [Authorize(Roles = "Admin,Agente")]
        public async Task<IActionResult> ObterClientes()
        {
            var clientes = await _usuarioService.ObterClientesAsync();
            return Ok(clientes);
        }

        [HttpGet("agentes")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ObterAgentes()
        {
            var agentes = await _usuarioService.ObterAgentesAsync();
            return Ok(agentes);
        }

        [HttpGet("administradores")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ObterAdministradores()
        {
            var admins = await _usuarioService.ObterAdministradoresAsync();
            return Ok(admins);
        }

        // ============================================
        // ✅ NOVOS ENDPOINTS - PERFIL E SENHA
        // ============================================

        [HttpGet("perfil")]
        [Authorize]
        public async Task<IActionResult> ObterPerfil()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var resultado = await _usuarioService.ObterUsuarioPorIdAsync(userId);
            return Ok(resultado); // ✅ Retorna UsuarioResponseDto
        }

        [HttpPut("perfil")]
        [Authorize]
        public async Task<IActionResult> AtualizarPerfil([FromBody] AtualizarUsuarioDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var sucesso = await _usuarioService.AtualizarUsuarioAsync(userId, dto);
            if (!sucesso)
                return BadRequest();

            var usuarioAtualizado = await _usuarioService.ObterUsuarioPorIdAsync(userId);
            return Ok(usuarioAtualizado); // ✅ Retorna UsuarioResponseDto
        }

        [HttpPut("alterar-senha")]
        [Authorize]
        public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var sucesso = await _usuarioService.AlterarSenhaAsync(userId, dto);

            return Ok(new
            {
                sucesso,
                mensagem = sucesso ? "Senha alterada com sucesso" : "Erro ao alterar senha"
            });
        }
    }
}