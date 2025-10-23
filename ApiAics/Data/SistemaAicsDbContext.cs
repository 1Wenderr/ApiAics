using ApiAics.Models;
using Microsoft.EntityFrameworkCore;
using ApiAics.Data.Map;

namespace ApiAics.Data
{
    public class SistemaAicsDbContext : DbContext
    {
        public SistemaAicsDbContext(DbContextOptions<SistemaAicsDbContext> options) : base(options)
        {
        }

        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<UsuarioJuriModel> UsuariosJuri { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}
