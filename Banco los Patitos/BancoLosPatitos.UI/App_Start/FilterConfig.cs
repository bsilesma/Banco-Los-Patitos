using System.Web;
using System.Web.Mvc;

namespace BancoLosPatitos.UI
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());

            // Todas las páginas exigen sesión; las de Cuenta que no la necesitan usan AllowAnonymous.
            filters.Add(new AuthorizeAttribute());
        }
    }
}
