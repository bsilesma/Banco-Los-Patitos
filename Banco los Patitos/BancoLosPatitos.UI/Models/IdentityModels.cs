using Microsoft.AspNet.Identity.EntityFramework;

namespace BancoLosPatitos.UI.Models
{
    public class ApplicationUser : IdentityUser
    {
    }

    // Usa la misma base de datos del sistema; las tablas AspNet* se crean con las migraciones de MigracionesIdentity.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("BancoLosPatitosConnection", throwIfV1Schema: false)
        {
        }
    }
}
