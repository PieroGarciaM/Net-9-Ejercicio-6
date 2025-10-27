// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using ProductosApi.Models;

namespace ProductosApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Si quieres forzar nombres o configuraciones adicionales, hazlo aquí.
            base.OnModelCreating(modelBuilder);
        }
    }
}
