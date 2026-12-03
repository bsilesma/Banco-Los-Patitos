using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas;
using BancoLosPatitos.Abstracciones.ModelosParaUI;

namespace BancoLosPatitos.LogicaDeNegocio.Cuentas
{
    internal static class ValidadorDeCuenta
    {
        private const int LargoMaximoDelCorreo = 200;

        public static void ValidarInicioDeSesion(InicioDeSesionDto inicioDeSesion)
        {
            if (inicioDeSesion == null)
            {
                throw new ReglaDeNegocioException("No se recibieron los datos para iniciar sesión.");
            }

            ValidacionesComunes.ValidarTexto(inicioDeSesion.CorreoElectronico, "Correo electrónico", LargoMaximoDelCorreo);
            ValidarContrasena(inicioDeSesion.Contrasena);
        }

        public static void ValidarRegistro(RegistroDeCuentaDto registro)
        {
            if (registro == null)
            {
                throw new ReglaDeNegocioException("No se recibieron los datos de la cuenta.");
            }

            ValidacionesComunes.ValidarTexto(registro.CorreoElectronico, "Correo electrónico", LargoMaximoDelCorreo);
            ValidacionesComunes.ValidarCorreo(registro.CorreoElectronico);
            ValidarContrasena(registro.Contrasena);

            if (registro.Rol != RolesDelSistema.Administrador && registro.Rol != RolesDelSistema.Cajero)
            {
                throw new ReglaDeNegocioException("Debe seleccionar un rol válido.");
            }
        }

        // La contraseña no se recorta: los espacios también forman parte de ella.
        private static void ValidarContrasena(string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena))
            {
                throw new ReglaDeNegocioException("El campo Contraseña es obligatorio.");
            }
        }
    }
}
