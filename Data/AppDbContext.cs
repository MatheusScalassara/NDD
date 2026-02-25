using Microsoft.EntityFrameworkCore;
using NDD.Models;

namespace NDD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Gestor> Gestores { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<TerceiroSetor> TerceiroSetores { get; set; }
        public DbSet<DocumentoTemporario> DocumentosTemporarios { get; set; }
        public DbSet<DocumentoDefinitivo> DocumentosDefinitivos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Instituicao>().ToTable("Instituicoes");
            modelBuilder.Entity<Documentos>().ToTable("Documentos");
        }

    }
}
