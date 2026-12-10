using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.AccesoADatos.Contexto;
using BancoLosPatitos.AccesoADatos.Entidades;
using BancoLosPatitos.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.LogicaDeNegocio.Configuraciones;
using System.Linq;

namespace BancoLosPatitos.LogicaDeNegocio.Sinpes.SincronizarSinpe
{
    public class SincronizarSinpeLN : ISincronizarSinpeLN
    {
        public void Sincronizar(int idSinpe, int idComercio, OrigenDeSincronizacion origen)
        {
            using (var contexto = new BancoLosPatitosContext())
            using (var transaccion = contexto.Database.BeginTransaction())
            {
                try
                {
                    var sinpe = contexto.Sinpes
                        .FirstOrDefault(x => x.IdSinpe == idSinpe);

                    if (sinpe == null)
                    {
                        throw new ReglaDeNegocioException("El SINPE que intenta sincronizar no existe.");
                    }

                    // El teléfono SINPE es único entre todas las cajas, así que identifica a una sola.
                    var caja = contexto.Cajas
                        .FirstOrDefault(x => x.TelefonoSINPE == sinpe.TelefonoDestinatario);

                    if (caja == null)
                    {
                        throw new ReglaDeNegocioException("No existe una caja con el teléfono " + sinpe.TelefonoDestinatario + ".");
                    }

                    // Se revisa antes que el estado para no dar detalles de SINPE de otros comercios.
                    if (caja.IdComercio != idComercio)
                    {
                        throw new ReglaDeNegocioException("El SINPE no pertenece a una caja de este comercio.");
                    }

                    if (sinpe.Estado)
                    {
                        throw new ReglaDeNegocioException("El SINPE ya está sincronizado.");
                    }

                    if (!caja.Estado)
                    {
                        throw new ReglaDeNegocioException("La caja " + caja.Nombre + " está inactiva y no puede sincronizar SINPE.");
                    }

                    var comercio = contexto.Comercios
                        .First(x => x.IdComercio == caja.IdComercio);

                    ValidadorDeSincronizacion.Validar(contexto, comercio, origen);

                    Sinpe anterior = Copiar(sinpe);

                    sinpe.Estado = true;

                    contexto.SaveChanges();

                    IRegistrarEventoLN bitacora = new RegistrarEventoLN(contexto);
                    bitacora.Registrar(new EventoBitacoraDto
                    {
                        TablaDeEvento = TablasDeEvento.Sinpe,
                        TipoDeEvento = TiposDeEvento.Editar,
                        DescripcionDeEvento = "Se sincronizó el SINPE " + sinpe.IdSinpe + " de la caja " + caja.Nombre + ".",
                        DatosAnteriores = anterior,
                        DatosPosteriores = sinpe
                    });

                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        public bool PuedeSincronizar(int idCaja, OrigenDeSincronizacion origen)
        {
            using (var contexto = new BancoLosPatitosContext())
            {
                var caja = contexto.Cajas
                    .FirstOrDefault(x => x.IdCaja == idCaja);

                if (caja == null || !caja.Estado)
                {
                    return false;
                }

                var comercio = contexto.Comercios
                    .First(x => x.IdComercio == caja.IdComercio);

                return ValidadorDeSincronizacion.ObtenerMotivoDeRechazo(contexto, comercio, origen) == null;
            }
        }

        // Copia los valores antes de modificarlos, porque la entidad original cambia al sincronizar.
        private static Sinpe Copiar(Sinpe sinpe)
        {
            return new Sinpe
            {
                IdSinpe = sinpe.IdSinpe,
                TelefonoOrigen = sinpe.TelefonoOrigen,
                NombreOrigen = sinpe.NombreOrigen,
                TelefonoDestinatario = sinpe.TelefonoDestinatario,
                NombreDestinatario = sinpe.NombreDestinatario,
                Monto = sinpe.Monto,
                FechaDeRegistro = sinpe.FechaDeRegistro,
                Descripcion = sinpe.Descripcion,
                Estado = sinpe.Estado
            };
        }
    }
}
