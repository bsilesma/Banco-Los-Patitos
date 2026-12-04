using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cajas.ObtenerCaja;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.ListarSinpePorCaja;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.API.Filters;
using BancoLosPatitos.API.Models;
using BancoLosPatitos.LogicaDeNegocio.Cajas.ObtenerCaja;
using BancoLosPatitos.LogicaDeNegocio.Sinpes.ListarSinpePorCaja;
using BancoLosPatitos.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using BancoLosPatitos.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace BancoLosPatitos.API.Controllers
{
    [AutorizarToken]
    [RoutePrefix("api/sinpe")]
    public class SinpeController : ControladorBaseApi
    {
        private readonly IObtenerCajaLN _obtenerCaja;
        private readonly IListarSinpePorCajaLN _listarSinpePorCaja;
        private readonly ISincronizarSinpeLN _sincronizarSinpe;
        private readonly IRegistrarSinpeLN _registrarSinpe;

        public SinpeController()
        {
            _obtenerCaja = new ObtenerCajaLN();
            _listarSinpePorCaja = new ListarSinpePorCajaLN();
            _sincronizarSinpe = new SincronizarSinpeLN();
            _registrarSinpe = new RegistrarSinpeLN();
        }

        protected override string TablaDeEvento
        {
            get { return TablasDeEvento.Sinpe; }
        }

        [HttpGet]
        [Route("caja/{telefono}")]
        public IHttpActionResult ConsultarSinpe(string telefono)
        {
            try
            {
                int idComercio = IdComercioDelToken;
                IHttpActionResult sinAcceso = RevisarAccesoDelComercio(idComercio);

                if (sinAcceso != null)
                {
                    return sinAcceso;
                }

                CajaDto caja = _obtenerCaja.BuscarPorTelefono(telefono);

                if (caja == null)
                {
                    return Responder(HttpStatusCode.NotFound, false, "No existe una caja con el teléfono " + telefono + ".");
                }

                // Un comercio solo puede consultar los SINPE de sus propias cajas.
                if (caja.IdComercio != idComercio)
                {
                    return Responder(HttpStatusCode.Forbidden, false, "El teléfono " + telefono + " no pertenece a una caja de su comercio.");
                }

                List<SinpeConsultadoDto> sinpes = _listarSinpePorCaja.ObtenerPorTelefono(caja.TelefonoSINPE)
                    .Select(ConvertirASinpeConsultado)
                    .ToList();

                return Ok(sinpes);
            }
            catch (Exception ex)
            {
                return ResponderErrorInesperado(ex);
            }
        }

        [HttpPut]
        [Route("sincronizar/{idSinpe:int}")]
        public IHttpActionResult SincronizarSinpe(int idSinpe)
        {
            try
            {
                int idComercio = IdComercioDelToken;
                IHttpActionResult sinAcceso = RevisarAccesoDelComercio(idComercio);

                if (sinAcceso != null)
                {
                    return sinAcceso;
                }

                // Misma interfaz que usa la web; desde el API solo sincronizan comercios Externa o Ambas.
                _sincronizarSinpe.Sincronizar(idSinpe, idComercio, OrigenDeSincronizacion.Externa);

                return Responder(HttpStatusCode.OK, true, "El SINPE " + idSinpe + " se sincronizó correctamente.");
            }
            catch (ReglaDeNegocioException ex)
            {
                return Responder(HttpStatusCode.BadRequest, false, ex.Message);
            }
            catch (Exception ex)
            {
                return ResponderErrorInesperado(ex);
            }
        }

        // Como una entidad financiera, el comercio con token puede registrar el pago hacia cualquier caja activa.
        [HttpPost]
        [Route("recibir")]
        public IHttpActionResult RecibirSinpe([FromBody] SinpeRecibidoDto sinpeRecibido)
        {
            try
            {
                IHttpActionResult sinAcceso = RevisarAccesoDelComercio(IdComercioDelToken);

                if (sinAcceso != null)
                {
                    return sinAcceso;
                }

                if (!ModelState.IsValid)
                {
                    return Responder(HttpStatusCode.BadRequest, false, "Los datos del SINPE no tienen el formato esperado. Revise que el monto sea un número.");
                }

                _registrarSinpe.Registrar(ConvertirASinpe(sinpeRecibido));

                return Responder(HttpStatusCode.OK, true, "Se registró el SINPE hacia el teléfono " + sinpeRecibido.TelefonoDestinatario.Trim() + ".");
            }
            catch (ReglaDeNegocioException ex)
            {
                return Responder(HttpStatusCode.BadRequest, false, ex.Message);
            }
            catch (Exception ex)
            {
                return ResponderErrorInesperado(ex);
            }
        }

        private static SinpeConsultadoDto ConvertirASinpeConsultado(SinpeDto sinpe)
        {
            return new SinpeConsultadoDto
            {
                IdSinpe = sinpe.IdSinpe,
                TelefonoOrigen = sinpe.TelefonoOrigen,
                NombreOrigen = sinpe.NombreOrigen,
                TelefonoDestinatario = sinpe.TelefonoDestinatario,
                NombreDestinatario = sinpe.NombreDestinatario,
                Monto = sinpe.Monto.GetValueOrDefault(),
                Descripcion = sinpe.Descripcion,
                Fecha = sinpe.FechaDeRegistro,
                Estado = sinpe.Estado
            };
        }

        // Si no llegó el cuerpo, se envía null y la lógica de negocio responde que faltan los datos.
        private static SinpeDto ConvertirASinpe(SinpeRecibidoDto sinpeRecibido)
        {
            if (sinpeRecibido == null)
            {
                return null;
            }

            return new SinpeDto
            {
                TelefonoOrigen = sinpeRecibido.TelefonoOrigen,
                NombreOrigen = sinpeRecibido.NombreOrigen,
                TelefonoDestinatario = sinpeRecibido.TelefonoDestinatario,
                Monto = sinpeRecibido.Monto,
                Descripcion = sinpeRecibido.Descripcion
            };
        }
    }
}
