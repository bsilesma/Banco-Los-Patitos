using BancoLosPatitos.API.Models;
using System.Net;
using System.Web.Http;

namespace BancoLosPatitos.API.Controllers
{
    // Responde con el formato del API cuando la dirección no corresponde a ninguna ruta.
    public class RutaNoEncontradaController : ApiController
    {
        [AcceptVerbs("GET", "POST", "PUT", "DELETE", "PATCH")]
        public IHttpActionResult Responder()
        {
            return Content(HttpStatusCode.NotFound, new RespuestaApiDto
            {
                EsValido = false,
                Mensaje = "La ruta solicitada no existe en el API. Revise la dirección."
            });
        }
    }
}
