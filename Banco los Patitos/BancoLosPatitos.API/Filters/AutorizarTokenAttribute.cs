using BancoLosPatitos.API.Models;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace BancoLosPatitos.API.Filters
{
    // Igual que Authorize, pero el 401 sale con el formato EsValido y Mensaje del API.
    public class AutorizarTokenAttribute : AuthorizeAttribute
    {
        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
        {
            actionContext.Response = actionContext.Request.CreateResponse(
                HttpStatusCode.Unauthorized,
                new RespuestaApiDto
                {
                    EsValido = false,
                    Mensaje = "Debe enviar un token válido en el encabezado Authorization (Bearer). Si venció, solicite uno nuevo."
                });
        }
    }
}
