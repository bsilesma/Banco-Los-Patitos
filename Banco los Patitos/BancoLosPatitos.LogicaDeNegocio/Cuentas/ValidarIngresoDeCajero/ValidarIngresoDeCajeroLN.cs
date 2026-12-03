using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarIngresoDeCajero;
using BancoLosPatitos.AccesoADatos.Contexto;
using System;
using System.Linq;

namespace BancoLosPatitos.LogicaDeNegocio.Cuentas.ValidarIngresoDeCajero
{
    public class ValidarIngresoDeCajeroLN : IValidarIngresoDeCajeroLN
    {
        public int Validar(Guid idNetUser)
        {
            using (var contexto = new BancoLosPatitosContext())
            {
                var usuario = contexto.Usuarios
                    .Where(x => x.IdNetUser == idNetUser)
                    .Select(x => new { x.IdComercio, x.Estado })
                    .FirstOrDefault();

                if (usuario == null)
                {
                    throw new ReglaDeNegocioException("Su cuenta no está vinculada a un usuario de comercio. Contacte al administrador.");
                }

                if (!usuario.Estado)
                {
                    throw new ReglaDeNegocioException("Su usuario está inactivo. Contacte al administrador.");
                }

                bool comercioActivo = contexto.Comercios
                    .Any(x => x.IdComercio == usuario.IdComercio && x.Estado);

                if (!comercioActivo)
                {
                    throw new ReglaDeNegocioException("El comercio al que pertenece está inactivo. Contacte al administrador.");
                }

                return usuario.IdComercio;
            }
        }
    }
}
