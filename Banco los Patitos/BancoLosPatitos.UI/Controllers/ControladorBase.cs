using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarIngresoDeCajero;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.LogicaDeNegocio.Cuentas.ValidarIngresoDeCajero;
using BancoLosPatitos.UI.Filters;
using Microsoft.AspNet.Identity;
using System;
using System.Web.Mvc;

namespace BancoLosPatitos.UI.Controllers
{
    public abstract class ControladorBase : Controller
    {
        protected const string MensajeDeErrorInesperado = "Ocurrió un error inesperado. Intente de nuevo.";

        private readonly IRegistrarEventoLN _registrarEvento;
        private readonly IValidarIngresoDeCajeroLN _validarIngresoDeCajero;

        protected ControladorBase()
        {
            _registrarEvento = new RegistrarEventoLN();
            _validarIngresoDeCajero = new ValidarIngresoDeCajeroLN();
        }

        protected abstract string TablaDeEvento { get; }

        protected void RegistrarError(Exception excepcion)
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
                // Si la bitácora falla, el usuario igual recibe el mensaje de error.
            }
        }

        // Registra lo que se escapa del try/catch de una acción y que HandleErrorAttribute ya mostró como página de error.
        // Si no lo manejó, el error sigue hasta Application_Error y se registra allá.
        protected override void OnException(ExceptionContext filterContext)
        {
            if (filterContext.ExceptionHandled)
            {
                RegistrarError(filterContext.Exception);
            }

            base.OnException(filterContext);
        }

        // El administrador puede entrar a todos los comercios; el cajero solo al suyo.
        protected bool PuedeAdministrarComercio(int idComercio)
        {
            if (User.IsInRole(RolesDelSistema.Administrador))
            {
                return true;
            }

            return ObtenerComercioDelCajero() == idComercio;
        }

        // Es null si el usuario no es cajero o si su usuario o su comercio ya no están activos.
        protected int? ObtenerComercioDelCajero()
        {
            if (!User.IsInRole(RolesDelSistema.Cajero))
            {
                return null;
            }

            try
            {
                return _validarIngresoDeCajero.Validar(Guid.Parse(User.Identity.GetUserId()));
            }
            catch (ReglaDeNegocioException)
            {
                return null;
            }
        }

        protected ActionResult MostrarAccesoDenegado()
        {
            return AutorizarRolAttribute.CrearAccesoDenegado(Response);
        }
    }
}
