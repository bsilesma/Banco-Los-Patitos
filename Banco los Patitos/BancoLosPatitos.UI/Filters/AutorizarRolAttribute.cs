using System.Web;
using System.Web.Mvc;

namespace BancoLosPatitos.UI.Filters
{
    public class AutorizarRolAttribute : AuthorizeAttribute
    {
        private const string VistaDeAccesoDenegado = "~/Views/Cuenta/AccesoDenegado.cshtml";

        // Con sesión pero sin el rol muestra Acceso denegado; sin sesión, OWIN redirige al inicio de sesión.
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                base.HandleUnauthorizedRequest(filterContext);
                return;
            }

            filterContext.Result = CrearAccesoDenegado(filterContext.HttpContext.Response);
        }

        // También lo usan los controllers cuando un cajero intenta entrar a un comercio que no es el suyo.
        public static ActionResult CrearAccesoDenegado(HttpResponseBase respuesta)
        {
            respuesta.StatusCode = 403;
            // Evita que IIS cambie esta vista por su propia página de error 403.
            respuesta.TrySkipIisCustomErrors = true;

            return new ViewResult { ViewName = VistaDeAccesoDenegado };
        }
    }
}
