using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cajas.ObtenerCaja;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.AccesoADatos.Contexto;
using BancoLosPatitos.AccesoADatos.Entidades;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace BancoLosPatitos.LogicaDeNegocio.Cajas.ObtenerCaja
{
    public class ObtenerCajaLN : IObtenerCajaLN
    {
        // Expresión que EF traduce a SQL; la comparten las dos búsquedas para no repetir el mapeo.
        private static readonly Expression<Func<Caja, CajaDto>> ConvertirADto = x => new CajaDto
        {
            IdCaja = x.IdCaja,
            IdComercio = x.IdComercio,
            Nombre = x.Nombre,
            Descripcion = x.Descripcion,
            TelefonoSINPE = x.TelefonoSINPE,
            FechaDeRegistro = x.FechaDeRegistro,
            FechaDeModificacion = x.FechaDeModificacion,
            Estado = x.Estado
        };

        public CajaDto BuscarPorId(int idCaja)
        {
            using (var contexto = new BancoLosPatitosContext())
            {
                return contexto.Cajas
                    .Where(x => x.IdCaja == idCaja)
                    .Select(ConvertirADto)
                    .FirstOrDefault();
            }
        }

        // El teléfono SINPE es único entre todas las cajas, así que identifica a una sola.
        public CajaDto BuscarPorTelefono(string telefonoSINPE)
        {
            if (string.IsNullOrWhiteSpace(telefonoSINPE))
            {
                return null;
            }

            string telefono = telefonoSINPE.Trim();

            using (var contexto = new BancoLosPatitosContext())
            {
                return contexto.Cajas
                    .Where(x => x.TelefonoSINPE == telefono)
                    .Select(ConvertirADto)
                    .FirstOrDefault();
            }
        }
    }
}
