using Microsoft.EntityFrameworkCore;
using mini_crm_app.ContactosApp.Data.Models;
using mini_crm_app.Data;

namespace mini_crm_app.Services
{
    public class ContactosServices
    {

        public interface IContactosService
        {
            Task<List<Contacto>> GetContactosAsync();
            Task<Contacto?> GetContactoByIdAsync(int id);
            Task<bool> GuardarContactoAsync(Contacto contacto);
            Task<bool> EliminarContactoAsync(int id);
            Task<bool> ExisteEmailAsync(string email, int? idExcluir = null);
        }

        public class ContactosService : IContactosService
        {
            private readonly IDbContextFactory<ContactosContext> _contextFactory;

            public ContactosService(IDbContextFactory<ContactosContext> contextFactory)
            {
                _contextFactory = contextFactory;
            }

            public async Task<List<Contacto>> GetContactosAsync()
            {
                using var context = await _contextFactory.CreateDbContextAsync();
                return await context.Contactos
                    .OrderByDescending(c => c.FechaCreacion)
                    .ToListAsync();
            }

            public async Task<Contacto?> GetContactoByIdAsync(int id)
            {
                using var context = await _contextFactory.CreateDbContextAsync();
                return await context.Contactos.FindAsync(id);
            }

            public async Task<bool> GuardarContactoAsync(Contacto contacto)
            {
                try
                {
                    using var context = await _contextFactory.CreateDbContextAsync();

                    // Verificar email duplicado
                    var emailExiste = await context.Contactos
                        .AnyAsync(c => c.Email == contacto.Email && c.Id != contacto.Id);

                    if (emailExiste)
                    {
                        return false;
                    }

                    if (contacto.Id == 0)
                    {
                        // Crear nuevo
                        contacto.FechaCreacion = DateTime.Now;
                        context.Contactos.Add(contacto);
                    }
                    else
                    {
                        // Actualizar existente
                        context.Contactos.Update(contacto);
                    }

                    await context.SaveChangesAsync();
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public async Task<bool> EliminarContactoAsync(int id)
            {
                try
                {
                    using var context = await _contextFactory.CreateDbContextAsync();
                    var contacto = await context.Contactos.FindAsync(id);

                    if (contacto == null)
                        return false;

                    context.Contactos.Remove(contacto);
                    await context.SaveChangesAsync();
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public async Task<bool> ExisteEmailAsync(string email, int? idExcluir = null)
            {
                using var context = await _contextFactory.CreateDbContextAsync();
                return await context.Contactos
                    .AnyAsync(c => c.Email == email && (!idExcluir.HasValue || c.Id != idExcluir.Value));
            }
        }

    }
}
