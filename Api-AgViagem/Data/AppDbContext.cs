using Api_AgViagem.Models.Entidades;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Api_AgViagem.Data
{
    public class AppDbContext : IdentityDbContext<Usuario>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Adicione seus DbSets customizados aqui
        // public DbSet<MinhaEntidade> MinhasEntidades { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configurações customizadas para suas entidades
            builder.Entity<Usuario>(entity =>
            {
                entity.Property(e => e.NomeUsuario)
                      .HasMaxLength(100);

                entity.Property(e => e.DataCriacao)
                      .HasDefaultValueSql("GETDATE()");
            });

            // Renomear tabelas do Identity (opcional)
            builder.Entity<Usuario>().ToTable("Usuarios");
            builder.Entity<IdentityRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<string>>().ToTable("UsuarioRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UsuarioClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UsuarioLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("UsuarioTokens");
        }

        public DbSet<Destino> Destinos { get; set; }
        public DbSet<Pacote> Pacotes { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
    }
}