using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Comercios.EditarComercio;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Comercios.ListarComercios;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Comercios.ObtenerComercio;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Comercios.RegistrarComercio;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.LogicaDeNegocio.Comercios.EditarComercio;
using BancoLosPatitos.LogicaDeNegocio.Comercios.ListarComercios;
using BancoLosPatitos.LogicaDeNegocio.Comercios.ObtenerComercio;
using BancoLosPatitos.LogicaDeNegocio.Comercios.RegistrarComercio;
using System;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace BancoLosPatitos.UI.Controllers
{
    [Authorize(Roles = RolesDelSistema.Administrador)]
    [RoutePrefix("api/comercio")]
    public class ComercioApiController : ApiController
    {
        private const string EncabezadoDeSeguridad = "X-Comercio-Request";

        private readonly IListarComerciosLN _listarComercios;
        private readonly IObtenerComercioLN _obtenerComercio;
        private readonly IRegistrarComercioLN _registrarComercio;
        private readonly IEditarComercioLN _editarComercio;
        private readonly IRegistrarEventoLN _registrarEvento;

        public ComercioApiController()
        {
            _listarComercios = new ListarComerciosLN();
            _obtenerComercio = new ObtenerComercioLN();
            _registrarComercio = new RegistrarComercioLN();
            _editarComercio = new EditarComercioLN();
            _registrarEvento = new RegistrarEventoLN();
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult ObtenerTodos()
        {
            try
            {
                var resultado = _listarComercios.Obtener()
                    .Select(CrearRespuesta)
                    .ToList();

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);

                return InternalServerError();
            }
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult ObtenerPorId(int id)
        {
            try
            {
                ComercioDto comercio = _obtenerComercio.BuscarPorId(id);

                if (comercio == null)
                {
                    return NotFound();
                }

                return Ok(CrearRespuesta(comercio));
            }
            catch (Exception ex)
            {
                RegistrarError(ex);

                return InternalServerError();
            }
        }

        [HttpPost]
        [Route("registrar")]
        public IHttpActionResult Registrar([FromBody] ComercioDto comercio)
        {
            try
            {
                // Protección básica contra CSRF: un formulario de otro sitio no puede enviar este encabezado.
                if (!Request.Headers.Contains(EncabezadoDeSeguridad))
                {
                    return BadRequest("Falta el encabezado de seguridad");
                }

                if (comercio == null)
                {
                    return BadRequest("Debe proporcionar los datos del comercio");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _registrarComercio.Registrar(comercio);

                return Content(HttpStatusCode.Created, new
                {
                    mensaje = "Comercio registrado correctamente",
                    identificacion = comercio.Identificacion.Trim()
                });
            }
            catch (ReglaDeNegocioException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);

                return InternalServerError();
            }
        }

        [HttpPut]
        [Route("editar/{id:int}")]
        public IHttpActionResult Editar(int id, [FromBody] ComercioDto comercio)
        {
            try
            {
                if (!Request.Headers.Contains(EncabezadoDeSeguridad))
                {
                    return BadRequest("Falta el encabezado de seguridad");
                }

                if (comercio == null)
                {
                    return BadRequest("Debe proporcionar los datos del comercio");
                }

                if (id != comercio.IdComercio)
                {
                    return BadRequest("Los identificadores no coinciden");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (_obtenerComercio.BuscarPorId(id) == null)
                {
                    return NotFound();
                }

                _editarComercio.Editar(comercio);

                return Ok(new
                {
                    mensaje = "Comercio actualizado correctamente",
                    id = id
                });
            }
            catch (ReglaDeNegocioException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);

                return InternalServerError();
            }
        }

        private static object CrearRespuesta(ComercioDto comercio)
        {
            return new
            {
                comercio.IdComercio,
                comercio.Identificacion,
                comercio.TipoIdentificacion,
                comercio.Nombre,
                comercio.TipoDeComercio,
                comercio.Telefono,
                comercio.CorreoElectronico,
                comercio.Direccion,
                comercio.FechaDeRegistro,
                comercio.FechaDeModificacion,
                comercio.Estado
            };
        }

        private void RegistrarError(Exception excepcion)
        {
            try
            {
                _registrarEvento.Registrar(new EventoBitacoraDto
                {
                    TablaDeEvento = TablasDeEvento.Comercios,
                    TipoDeEvento = TiposDeEvento.Error,
                    DescripcionDeEvento = excepcion.GetBaseException().Message,
                    StackTrace = excepcion.StackTrace
                });
            }
            catch (Exception)
            {
                // Si la bitácora falla, el cliente igual recibe el error 500.
            }
        }
    }
}
