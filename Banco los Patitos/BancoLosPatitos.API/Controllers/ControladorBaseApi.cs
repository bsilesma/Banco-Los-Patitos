using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Comercios.ValidarAccesoAlApi;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.API.Models;
using BancoLosPatitos.API.Seguridad;
using BancoLosPatitos.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.LogicaDeNegocio.Comercios.ValidarAccesoAlApi;
using System;
using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Web.Http;

namespace BancoLosPatitos.API.Controllers
{
    public abstract class ControladorBaseApi : ApiController
    {
        protected const string MensajeDeErrorInesperado = "Ocurrió un error inesperado. Intente de nuevo.";

        private readonly IRegistrarEventoLN _registrarEvento;
        private readonly IValidarAccesoAlApiLN _validarAccesoAlApi;

        protected ControladorBaseApi()
        {
            _registrarEvento = new RegistrarEventoLN();
            _validarAccesoAlApi = new ValidarAccesoAlApiLN();
        }

        protected abstract string TablaDeEvento { get; }

        // Comercio al que se le entregó el token con el que llegó la petición.
        protected int IdComercioDelToken
        {
            get
            {
                var identidad = User.Identity as ClaimsIdentity;
                Claim claim = identidad == null ? null : identidad.FindFirst(GeneradorDeToken.ClaimIdComercio);
                int idComercio;

                if (claim == null || !int.TryParse(claim.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out idComercio))
                {
                    throw new InvalidOperationException("El token no indica el comercio.");
                }

                return idComercio;
            }
        }

        // Devuelve un 401 si el comercio no tiene acceso al API, o null si puede continuar.
        // El token no se puede anular antes de vencer, por eso se revisa también en cada petición.
        protected IHttpActionResult RevisarAccesoDelComercio(int idComercio)
        {
            try
            {
                _validarAccesoAlApi.Validar(idComercio);

                return null;
            }
            catch (ReglaDeNegocioException ex)
            {
                return Responder(HttpStatusCode.Unauthorized, false, ex.Message);
            }
        }

        protected IHttpActionResult Responder(HttpStatusCode codigo, bool esValido, string mensaje)
        {
            return Content(codigo, new RespuestaApiDto { EsValido = esValido, Mensaje = mensaje });
        }

        protected IHttpActionResult ResponderErrorInesperado(Exception excepcion)
        {
            RegistrarError(excepcion);

            return Responder(HttpStatusCode.InternalServerError, false, MensajeDeErrorInesperado);
        }

        private void RegistrarError(Exception excepcion)
        {
            try
            {
                _registrarEvento.Registrar(new EventoBitacoraDto
                {
                    TablaDeEvento = TablaDeEvento,
                    TipoDeEvento = TiposDeEvento.Error,
                    DescripcionDeEvento = excepcion.GetBaseException().Message,
                    StackTrace = excepcion.StackTrace
                });
            }
            catch (Exception)
            {
                // Si la bitácora falla, el cliente igual recibe la respuesta de error.
            }
        }
    }
}
