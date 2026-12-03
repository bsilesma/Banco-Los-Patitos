using BancoLosPatitos.AccesoADatos.Entidades;

namespace BancoLosPatitos.LogicaDeNegocio.Usuarios
{
    internal static class CopiadorDeUsuario
    {
        // Copia los valores antes de modificarlos, porque la entidad original cambia al editar.
        public static Usuario Copiar(Usuario usuario)
        {
            return new Usuario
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
