using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using BancoLosPatitos.AccesoADatos.Contexto;
using BancoLosPatitos.AccesoADatos.Entidades;
using System.Linq;

namespace BancoLosPatitos.LogicaDeNegocio.Configuraciones
{
    internal static class ValidadorDeSincronizacion
    {
        private const int TipoPlataforma = 1;
        private const int TipoExterna = 2;
        private const int TipoAmbas = 3;

        // Revisa que el comercio esté activo y que su configuración permita sincronizar desde el origen indicado.
        public static void Validar(BancoLosPatitosContext contexto, Comercio comercio, OrigenDeSincronizacion origen)
        {
            string motivo = ObtenerMotivoDeRechazo(contexto, comercio, origen);

            if (motivo != null)
            {
                throw new ReglaDeNegocioException(motivo);
            }
        }

        // Devuelve null cuando el comercio sí puede sincronizar.
        public static string ObtenerMotivoDeRechazo(BancoLosPatitosContext contexto, Comercio comercio, OrigenDeSincronizacion origen)
        {
            if (!comercio.Estado)
            {
                return "El comercio " + comercio.Nombre + " está inactivo y no puede sincronizar SINPE.";
            }

            var configuracion = contexto.Configuraciones
                .FirstOrDefault(x => x.IdComercio == comercio.IdComercio);

            if (configuracion == null)
            {
                return "El comercio " + comercio.Nombre + " no tiene una configuración registrada y no puede sincronizar SINPE.";
            }

            if (!configuracion.Estado)
            {
                return "La configuración del comercio " + comercio.Nombre + " está inactiva y no puede sincronizar SINPE.";
            }

            if (PermiteOrigen(configuracion.TipoConfiguracion, origen))
            {
                return null;
            }

            if (origen == OrigenDeSincronizacion.Plataforma)
            {
                return "La configuración del comercio " + comercio.Nombre + " es Externa; sus SINPE se sincronizan por medio del API.";
            }

            return "La configuración del comercio " + comercio.Nombre + " es Plataforma; sus SINPE se sincronizan desde la aplicación web.";
        }

        private static bool PermiteOrigen(int tipoConfiguracion, OrigenDeSincronizacion origen)
        {
            if (tipoConfiguracion == TipoAmbas)
            {
                return true;
            }

            return origen == OrigenDeSincronizacion.Plataforma
                ? tipoConfiguracion == TipoPlataforma
                : tipoConfiguracion == TipoExterna;
        }
    }
}
