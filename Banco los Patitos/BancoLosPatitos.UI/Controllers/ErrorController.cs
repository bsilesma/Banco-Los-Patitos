using System.Web.Mvc;

namespace BancoLosPatitos.UI.Controllers
{
    // Cualquier visitante puede llegar a una página de error, con o sin sesión.
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        // customErrors redirige aquí cuando un error se escapa de los controllers.
        public ActionResult Index()
        {
            return View("Error");
        }

        // IIS ejecuta esta acción para toda respuesta 404 (httpErrors del Web.config).
        public ActionResult NoEncontrado()
        {
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;

            return View();
        }
    }
}
