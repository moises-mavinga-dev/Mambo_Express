using Mambo_Express.Models.Dto.UsuarioDto;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Mambo_Express.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager; // ← ADICIONE ISTO
        private readonly IConfiguration _configuration;

        public UsuarioService(
            UserManager<Usuario> userManager,
            SignInManager<Usuario> signInManager,
            RoleManager<IdentityRole> roleManager, // ← ADICIONE ISTO
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager; // ← ADICIONE ISTO
            _configuration = configuration;
        }

        // ============================================
        // MÉTODO AUXILIAR: MAPEAR USUÁRIO
        // ============================================
        private async Task<UsuarioResponseDto> MapearUsuarioAsync(Usuario usuario)
        {
            var roles = await _userManager.GetRolesAsync(usuario);

            return new UsuarioResponseDto
            {
                Id = usuario.Id,
                NomeUsuario = usuario.NomeUsuario ?? string.Empty,
                Email = usuario.Email ?? string.Empty,
                Telefone = usuario.PhoneNumber,
                DataCriacao = usuario.DataCriacao,
                Roles = roles.ToList(),
                Ativo = !usuario.LockoutEnabled || usuario.LockoutEnd == null || usuario.LockoutEnd < DateTime.Now
            };
        }

        // ============================================
        // MÉTODO AUXILIAR: GERAR TOKEN JWT
        // ============================================
        private async Task<string> GerarTokenAsync(Usuario usuario)
        {
            var roles = await _userManager.GetRolesAsync(usuario);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id),
                new Claim(ClaimTypes.Name, usuario.UserName ?? string.Empty),
                new Claim(ClaimTypes.Email, usuario.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Adiciona roles aos claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "sua-chave-secreta-super-segura-aqui")
            );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiration = DateTime.Now.AddHours(3);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ============================================
        // REGISTRAR
        // ============================================
        public async Task<LoginResponseDto> RegistrarUsuarioAsync(RegistroDto registroDto)
        {
            var usuario = new Usuario
            {
                UserName = registroDto.Email,
                Email = registroDto.Email,
                NomeUsuario = registroDto.NomeUsuario,
                DataCriacao = DateTime.Now
            };

            var resultado = await _userManager.CreateAsync(usuario, registroDto.Password);

            if (!resultado.Succeeded)
            {
                throw new Exception($"Erro ao criar usuário: {string.Join(", ", resultado.Errors.Select(e => e.Description))}");
            }

            // Verificação de roles
            if (registroDto.Role != null && registroDto.Role.Any())
            {
                foreach (var role in registroDto.Role)
                {
                    var roleExists = await _roleManager.RoleExistsAsync(role);
                    if (!roleExists)
                    {
                        throw new Exception($"A role '{role}' não existe. Roles válidas: Admin, Agente, Cliente");
                    }
                }

                await _userManager.AddToRolesAsync(usuario, registroDto.Role);
            }

            var token = await GerarTokenAsync(usuario);
            var usuarioDto = await MapearUsuarioAsync(usuario);

            return new LoginResponseDto
            {
                Token = token,
                Usuario = usuarioDto,
                Expiration = DateTime.Now.AddHours(3)
            };
        }

        // ============================================
        // LOGIN
        // ============================================
        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var usuario = await _userManager.FindByEmailAsync(loginDto.Email);

            if (usuario == null)
            {
                throw new Exception("Email ou senha incorretos");
            }

            var resultado = await _signInManager.CheckPasswordSignInAsync(usuario, loginDto.Password, false);

            if (!resultado.Succeeded)
            {
                throw new Exception("Email ou senha incorretos");
            }

            var token = await GerarTokenAsync(usuario);
            var usuarioDto = await MapearUsuarioAsync(usuario);

            return new LoginResponseDto
            {
                Token = token,
                Usuario = usuarioDto,
                Expiration = DateTime.Now.AddHours(3)
            };
        }

        // ============================================
        // OBTER POR ID
        // ============================================
        public async Task<UsuarioResponseDto> ObterUsuarioPorIdAsync(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
            {
                throw new Exception("Usuário não encontrado");
            }

            return await MapearUsuarioAsync(usuario);
        }

        // ============================================
        // OBTER TODOS
        // ============================================
        public async Task<IEnumerable<UsuarioResponseDto>> ObterTodosUsuariosAsync()
        {
            var usuarios = await _userManager.Users.ToListAsync();
            var usuariosDto = new List<UsuarioResponseDto>();

            foreach (var usuario in usuarios)
            {
                usuariosDto.Add(await MapearUsuarioAsync(usuario));
            }

            return usuariosDto;
        }

        // ============================================
        // ATUALIZAR
        // ============================================
        public async Task<bool> AtualizarUsuarioAsync(string id, AtualizarUsuarioDto dto)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return false;

            if (!string.IsNullOrEmpty(dto.NomeUsuario))
                usuario.NomeUsuario= dto.NomeUsuario;

            if (!string.IsNullOrEmpty(dto.Email))
                usuario.Email = dto.Email;

            if (!string.IsNullOrEmpty(dto.Telefone))
                usuario.PhoneNumber = dto.Telefone;

            var resultado = await _userManager.UpdateAsync(usuario);
            return resultado.Succeeded;
        }

        // ============================================
        // DELETAR
        // ============================================
        public async Task<bool> DeletarUsuarioAsync(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return false;

            var resultado = await _userManager.DeleteAsync(usuario);
            return resultado.Succeeded;
        }

        // ============================================
        // ALTERAR SENHA
        // ============================================
        public async Task<bool> AlterarSenhaAsync(string userId, AlterarSenhaDto dto)
        {
            try
            {
                var usuario = await _userManager.FindByIdAsync(userId);

                if (usuario == null)
                    return false;

                var senhaValida = await _userManager.CheckPasswordAsync(usuario, dto.SenhaAtual);

                if (!senhaValida)
                    return false;

                var resultado = await _userManager.ChangePasswordAsync(
                    usuario,
                    dto.SenhaAtual,
                    dto.NovaSenha
                );

                return resultado.Succeeded;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao alterar senha: {ex.Message}");
                return false;
            }
        }

        // ============================================
        // OBTER CLIENTES
        // ============================================
        public async Task<IEnumerable<UsuarioResponseDto>> ObterClientesAsync()
        {
            var usuarios = await _userManager.GetUsersInRoleAsync("Cliente");
            var clientesDto = new List<UsuarioResponseDto>();

            foreach (var usuario in usuarios)
            {
                clientesDto.Add(await MapearUsuarioAsync(usuario));
            }

            return clientesDto;
        }

        // ============================================
        // OBTER AGENTES
        // ============================================
        public async Task<IEnumerable<UsuarioResponseDto>> ObterAgentesAsync()
        {
            var usuarios = await _userManager.GetUsersInRoleAsync("Agente");
            var agentesDto = new List<UsuarioResponseDto>();

            foreach (var usuario in usuarios)
            {
                agentesDto.Add(await MapearUsuarioAsync(usuario));
            }

            return agentesDto;
        }

        // ============================================
        // OBTER ADMINISTRADORES
        // ============================================
        public async Task<IEnumerable<UsuarioResponseDto>> ObterAdministradoresAsync()
        {
            var usuarios = await _userManager.GetUsersInRoleAsync("Admin");
            var adminsDto = new List<UsuarioResponseDto>();

            foreach (var usuario in usuarios)
            {
                adminsDto.Add(await MapearUsuarioAsync(usuario));
            }

            return adminsDto;
        }

        // ============================================
        // OUTROS MÉTODOS (implemente conforme necessário)
        // ============================================

        public async Task<bool> LogoutAsync(string userId)
        {
            // Implementar se necessário
            return true;
        }

        public async Task<UsuarioResponseDto> ObterUsuarioPorEmailAsync(string email)
        {
            var usuario = await _userManager.FindByEmailAsync(email);
            if (usuario == null) throw new Exception("Usuário não encontrado");
            return await MapearUsuarioAsync(usuario);
        }

        public async Task<bool> AtribuirRoleAsync(string userId, string role)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null) return false;
            var resultado = await _userManager.AddToRoleAsync(usuario, role);
            return resultado.Succeeded;
        }

        public async Task<bool> RemoverRoleAsync(string userId, string role)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null) return false;
            var resultado = await _userManager.RemoveFromRoleAsync(usuario, role);
            return resultado.Succeeded;
        }

        public async Task<IEnumerable<string>> ObterRolesUsuarioAsync(string userId)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null) return new List<string>();
            return await _userManager.GetRolesAsync(usuario);
        }

        public async Task<IEnumerable<UsuarioResponseDto>> ObterUsuariosPorRoleAsync(string role)
        {
            var usuarios = await _userManager.GetUsersInRoleAsync(role);
            var usuariosDto = new List<UsuarioResponseDto>();
            foreach (var usuario in usuarios)
            {
                usuariosDto.Add(await MapearUsuarioAsync(usuario));
            }
            return usuariosDto;
        }

        public async Task<bool> ValidarPermissaoAsync(string userId, string acao)
        {
            // Implementar lógica de permissões
            return true;
        }

        public async Task<bool> UsuarioExisteAsync(string email)
        {
            var usuario = await _userManager.FindByEmailAsync(email);
            return usuario != null;
        }
    }
}