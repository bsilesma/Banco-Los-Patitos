using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;

namespace BancoLosPatitos.UI.Models
{
    public static class InicializadorDeRoles
    {
        // Se llama al arrancar la aplicación para que los dos roles existan antes del primer registro.
        public static void CrearRoles()
        {
            using (var contexto = new ApplicationDbContext())
            using (var administradorDeRoles = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(contexto)))
            {
                CrearSiNoExiste(administradorDeRoles, RolesDelSistema.Administrador);
                CrearSiNoExiste(administradorDeRoles, RolesDelSistema.Cajero);
            }
        }

        private static void CrearSiNoExiste(RoleManager<IdentityRole> administradorDeRoles, string rol)
        {
            if (administradorDeRoles.RoleExists(rol))
            {
                return;
            }

            IdentityResult resultado = administradorDeRoles.Create(new IdentityRole(rol));

            if (!resultado.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", resultado.Errors));
            }
        }
    }
}
