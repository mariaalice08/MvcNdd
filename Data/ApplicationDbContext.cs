using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MvcNdd.Models;

namespace MvcNdd.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<DocumentoDefinitivo> DocumentoDefinitivos { get; set; }
        public DbSet<DocumentoTemporario> DocumentoTemporarios { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Gestor> Gestoress { get; set; }
        public DbSet<TerceiroSetor> TerceiroSetores { get; set; }
    }
}
