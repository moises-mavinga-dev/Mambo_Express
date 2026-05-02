using Mambo_Express.Models.Entidades;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Mambo_Express.Data
{
    public class AppDbContext : IdentityDbContext<Usuario>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ================= USUARIO =================
            builder.Entity<Usuario>(entity =>
            {
                entity.Property(e => e.NomeUsuario)
                      .HasMaxLength(100);

                entity.Property(e => e.DataCriacao)
                      .HasDefaultValueSql("GETDATE()");
            });

            // ================= PACOTE =================
            builder.Entity<Pacote>(entity =>
            {
                entity.Property(p => p.Preco)
                      .HasPrecision(18, 2); // 🔹 FIX
            });

            // ================= PAGAMENTO =================
            builder.Entity<Pagamento>(entity =>
            {
                entity.Property(p => p.Valor) 
                      .HasPrecision(18, 2); // 🔹 FIX
            }); 

            // ================= RESERVA =================
            builder.Entity<Reserva>(entity =>
            {
                entity.Property(r => r.ValorTotal)
                      .HasPrecision(18, 2); // 🔹 FIX
            });

            // ================= IDENTITY TABLES =================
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
