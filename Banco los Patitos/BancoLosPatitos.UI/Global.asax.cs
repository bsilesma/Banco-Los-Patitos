using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace BancoLosPatitos.UI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            InicializadorDeRoles.CrearRoles();
        }

        protected void Application_Error()
        {
            Exception excepcion = Server.GetLastError();
            HttpException excepcionHttp = excepcion as HttpException;

            // Una dirección que no existe no es una falla: se limpia el error y httpErrors muestra la página 404.
            if (excepcionHttp != null && excepcionHttp.GetHttpCode() == 404)
            {
                Server.ClearError();
                Response.Clear();
                Response.StatusCode = 404;
                return;
            }

            // Lo demás se registra en la bitácora y customErrors redirige a la página de error.
            RegistrarError(excepcion);
        }

        private void RegistrarError(Exception excepcion)
        {
            try
            {
                Exception causa = excepcion.GetBaseException();
                IRegistrarEventoLN registrarEvento = new RegistrarEventoLN();

                registrarEvento.Registrar(new EventoBitacoraDto
                {
                    TablaDeEvento = TablasDeEvento.Aplicacion,
                    TipoDeEvento = TiposDeEvento.Error,
                    DescripcionDeEvento = causa.Message + " Ruta: " + Request.Path,
                    StackTrace = causa.StackTrace
                });
            }
            catch (Exception)
            {
                // Si la bitácora falla, el usuario igual ve la página de error.
            }
        }
    }
}
