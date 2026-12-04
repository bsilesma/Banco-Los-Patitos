using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.API.Models;
using BancoLosPatitos.API.Seguridad;
using System;
using System.Web.Http;

namespace BancoLosPatitos.API.Controllers
{
    [RoutePrefix("api/autenticacion")]
    public class AutenticacionController : ControladorBaseApi
    {
        protected override string TablaDeEvento
        {
            get { return TablasDeEvento.Comercios; }
        }

        // Entrega el token solo a comercios activos con configuración activa Externa o Ambas; si no, responde 401.
        [HttpPost]
        [Route("token")]
        public IHttpActionResult GenerarToken([FromBody] SolicitudDeTokenDto solicitud)
        {
            try
            {
                int idComercio = solicitud == null ? 0 : solicitud.IdComercio;
                IHttpActionResult sinAcceso = RevisarAccesoDelComercio(idComercio);

                if (sinAcceso != null)
                {
                    return sinAcceso;
                }

                return Ok(new RespuestaDeTokenDto { Token = GeneradorDeToken.Generar(idComercio) });
            }
            catch (Exception ex)
            {
                return ResponderErrorInesperado(ex);
            }
        }
    }
}
