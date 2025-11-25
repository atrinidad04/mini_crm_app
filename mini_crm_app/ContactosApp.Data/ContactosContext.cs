using Microsoft.EntityFrameworkCore;
using mini_crm_app.ContactosApp.Data.Models;

namespace mini_crm_app.Data
{
    public class ContactosContext : DbContext
    {
        public ContactosContext(DbContextOptions<ContactosContext> options)
           : base(options)
        {
        }

        public DbSet<Contacto> Contactos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración adicional si es necesaria
            modelBuilder.Entity<Contacto>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nombre).IsRequired();
                entity.Property(c => c.Email).IsRequired();
                entity.HasIndex(c => c.Email).IsUnique();
            });

            // Datos de prueba
            modelBuilder.Entity<Contacto>().HasData(
                new Contacto
                {
                    Id = 1,
                    Nombre = "Juan Pérez",
                    Email = "juan@example.com",
                    Telefono = "809-555-0001",
                    Empresa = "Tech Solutions",
                    Notas = "Cliente potencial",
                    FechaCreacion = DateTime.Now.AddDays(-10)
                },
                new Contacto
                {
                    Id = 2,
                    Nombre = "María García",
                    Email = "maria@example.com",
                    Telefono = "809-555-0002",
                    Empresa = "Innovate Corp",
                    Notas = "Contacto de networking",
                    FechaCreacion = DateTime.Now.AddDays(-5)
                },
                new Contacto
                {
                    Id = 3,
                    Nombre = "Carlos Rodríguez",
                    Email = "carlos@example.com",
                    Telefono = "809-555-0003",
                    Empresa = "StartUp Inc",
                    FechaCreacion = DateTime.Now.AddDays(-2)
                }
            );
        }
    }
}
