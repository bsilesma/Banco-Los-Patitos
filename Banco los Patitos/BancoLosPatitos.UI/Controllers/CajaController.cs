using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cajas.EditarCaja;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cajas.ListarCajas;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cajas.ObtenerCaja;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cajas.RegistrarCaja;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Comercios.ObtenerComercio;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.LogicaDeNegocio.Cajas.EditarCaja;
using BancoLosPatitos.LogicaDeNegocio.Cajas.ListarCajas;
using BancoLosPatitos.LogicaDeNegocio.Cajas.ObtenerCaja;
using BancoLosPatitos.LogicaDeNegocio.Cajas.RegistrarCaja;
using BancoLosPatitos.LogicaDeNegocio.Comercios.ObtenerComercio;
using BancoLosPatitos.UI.Filters;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BancoLosPatitos.UI.Controllers
{
    [AutorizarRol(Roles = RolesDelSistema.AdministradorOCajero)]
    public class CajaController : ControladorBase
    {
        private readonly IListarCajasLN _listarCajas;
        private readonly IObtenerCajaLN _obtenerCaja;
        private readonly IRegistrarCajaLN _registrarCaja;
        private readonly IEditarCajaLN _editarCaja;
        private readonly IObtenerComercioLN _obtenerComercio;

        public CajaController()
        {
            _listarCajas = new ListarCajasLN();
            _obtenerCaja = new ObtenerCajaLN();
            _registrarCaja = new RegistrarCajaLN();
            _editarCaja = new EditarCajaLN();
            _obtenerComercio = new ObtenerComercioLN();
        }

        protected override string TablaDeEvento
        {
            get { return TablasDeEvento.Cajas; }
        }

        // Entrada del cajero desde el menú: abre las cajas de su comercio.
        public ActionResult MisCajas()
        {
            try
            {
                if (User.IsInRole(RolesDelSistema.Administrador))
                {
                    return RedirectToAction("ListarComercios", "Comercio");
                }

                int? idComercio = ObtenerComercioDelCajero();

                if (idComercio == null)
                {
                    return MostrarAccesoDenegado();
                }

                return RedirectToAction("ListarCajas", new { idComercio = idComercio.Value });
            }
            catch (Exception ex)
            {
                RegistrarError(ex);

                return View("Error");
            }
        }

        public ActionResult ListarCajas(int idComercio)
        {
            // Muestra la confirmación que deja Registrar o Editar al redirigir aquí.
            ViewBag.Mensaje = TempData["Mensaje"];

            try
            {
                if (!PuedeAdministrarComercio(idComercio))
                {
                    return MostrarAccesoDenegado();
                }

                ComercioDto comercio = _obtenerComercio.BuscarPorId(idComercio);

                if (comercio == null)
                {
                    return HttpNotFound();
                }

                CargarComercio(comercio);
                List<CajaDto> laListaDeCajas = _listarCajas.ObtenerPorComercio(idComercio);

                return View(laListaDeCajas);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);

                return View("Error");
            }
        }

        [HttpGet]
        public ActionResult RegistrarCaja(int idComercio)
        {
            try
            {
                if (!PuedeAdministrarComercio(idComercio))
                {
                    return MostrarAccesoDenegado();
                }

                ComercioDto comercio = _obtenerComercio.BuscarPorId(idComercio);

                if (comercio == null)
                {
                    return HttpNotFound();
                }

                CargarComercio(comercio);

                return View(new CajaDto { IdComercio = idComercio });
            }
            catch (Exception ex)
            {
                RegistrarError(ex);

                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegistrarCaja(CajaDto caja)
        {
            try
            {
                if (!PuedeAdministrarComercio(caja.IdComercio))
                {
                    return MostrarAccesoDenegado();
                }

                _registrarCaja.Registrar(caja);
                TempData["Mensaje"] = "Se registró la caja " + caja.Nombre.Trim() + ".";

                return RedirectToAction("ListarCajas", new { idComercio = caja.IdComercio });
            }
            catch (ReglaDeNegocioException ex)
            {
                ViewBag.Error = ex.Message;
                CargarComercio(_obtenerComercio.BuscarPorId(caja.IdComercio));

                return View(caja);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);
                ViewBag.Error = MensajeDeErrorInesperado;

                return View(caja);
            }
        }

        [HttpGet]
        public ActionResult EditarCaja(int id)
        {
            try
            {
                CajaDto caja = _obtenerCaja.BuscarPorId(id);

                if (caja == null)
                {
                    return HttpNotFound();
                }

                if (!PuedeAdministrarComercio(caja.IdComercio))
                {
                    return MostrarAccesoDenegado();
                }

                CargarComercio(_obtenerComercio.BuscarPorId(caja.IdComercio));

                return View(caja);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);

                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarCaja(CajaDto caja)
        {
            try
            {
                // Se revisa el comercio guardado de la caja, no el que viene en el formulario.
                CajaDto cajaGuardada = _obtenerCaja.BuscarPorId(caja.IdCaja);

                if (cajaGuardada != null && !PuedeAdministrarComercio(cajaGuardada.IdComercio))
                {
                    return MostrarAccesoDenegado();
                }

                _editarCaja.Editar(caja);
                TempData["Mensaje"] = "Se actualizó la caja " + caja.Nombre.Trim() + ".";

                return RedirectToAction("ListarCajas", new { idComercio = caja.IdComercio });
            }
            catch (ReglaDeNegocioException ex)
            {
                ViewBag.Error = ex.Message;
                CargarComercio(_obtenerComercio.BuscarPorId(caja.IdComercio));

                return View(caja);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);
                ViewBag.Error = MensajeDeErrorInesperado;

                return View(caja);
            }
        }

        // Las vistas muestran el nombre del comercio al que pertenecen las cajas.
        private void CargarComercio(ComercioDto comercio)
        {
            ViewBag.IdComercio = comercio == null ? 0 : comercio.IdComercio;
            ViewBag.NombreDelComercio = comercio == null ? string.Empty : comercio.Nombre;
            ViewBag.ComercioActivo = comercio != null && comercio.Estado;
        }
    }
}
