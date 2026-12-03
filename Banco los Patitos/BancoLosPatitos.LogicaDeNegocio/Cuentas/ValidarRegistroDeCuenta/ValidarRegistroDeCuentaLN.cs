using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarRegistroDeCuenta;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.AccesoADatos.Contexto;
using BancoLosPatitos.AccesoADatos.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace BancoLosPatitos.LogicaDeNegocio.Cuentas.ValidarRegistroDeCuenta
{
    public class ValidarRegistroDeCuentaLN : IValidarRegistroDeCuentaLN
    {
        public UsuarioDto Validar(RegistroDeCuentaDto registro)
        {
            ValidadorDeCuenta.ValidarRegistro(registro);

            if (registro.Rol != RolesDelSistema.Cajero)
            {
                return null;
            }

            string correo = registro.CorreoElectronico.Trim();

            using (var contexto = new BancoLosPatitosContext())
            {
                List<Usuario> usuarios = contexto.Usuarios
                    .Where(x => x.CorreoElectronico == correo)
                    .ToList();

                if (usuarios.Count == 0)
                {
                    throw new ReglaDeNegocioException("No existe un usuario de comercio con el correo " + correo + ". El administrador debe registrarlo primero en el módulo de Usuarios.");
                }

                // Pueden quedar correos repetidos de antes de la regla de correo único; así no se sabe a quién vincular.
                if (usuarios.Count > 1)
                {
                    throw new ReglaDeNegocioException("Hay más de un usuario de comercio con el correo " + correo + ". El administrador debe corregirlo antes de crear la cuenta.");
                }

                Usuario usuario = usuarios[0];

                if (usuario.IdNetUser != null)
                {
                    throw new ReglaDeNegocioException("El usuario con el correo " + correo + " ya tiene una cuenta registrada.");
                }

                if (!usuario.Estado)
                {
                    throw new ReglaDeNegocioException("El usuario con el correo " + correo + " está inactivo.");
                }

                bool comercioActivo = contexto.Comercios
                    .Any(x => x.IdComercio == usuario.IdComercio && x.Estado);

                if (!comercioActivo)
                {
                    throw new ReglaDeNegocioException("El comercio del usuario con el correo " + correo + " está inactivo.");
                }

                return new UsuarioDto
                {
                    IdUsuario = usuario.IdUsuario,
                    IdComercio = usuario.IdComercio,
                    IdNetUser = usuario.IdNetUser,
                    Nombres = usuario.Nombres,
                    PrimerApellido = usuario.PrimerApellido,
                    SegundoApellido = usuario.SegundoApellido,
                    Identificacion = usuario.Identificacion,
                    CorreoElectronico = usuario.CorreoElectronico,
                    FechaDeRegistro = usuario.FechaDeRegistro,
                    FechaDeModificacion = usuario.FechaDeModificacion,
                    Estado = usuario.Estado
                };
            }
        }
    }
}
