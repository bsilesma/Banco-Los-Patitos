using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Owin;

[assembly: OwinStartup(typeof(BancoLosPatitos.UI.Startup))]

namespace BancoLosPatitos.UI
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Sin sesión, cualquier página protegida redirige al inicio de sesión.
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Cuenta/IniciarSesion"),
                CookieHttpOnly = true,
                CookieSecure = CookieSecureOption.SameAsRequest
            });
        }
    }
}
