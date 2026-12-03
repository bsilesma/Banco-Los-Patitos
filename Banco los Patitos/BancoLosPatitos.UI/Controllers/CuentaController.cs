using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarIngresoDeCajero;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarInicioDeSesion;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarRegistroDeCuenta;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.VincularCuenta;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.LogicaDeNegocio.Cuentas.ValidarIngresoDeCajero;
using BancoLosPatitos.LogicaDeNegocio.Cuentas.ValidarInicioDeSesion;
using BancoLosPatitos.LogicaDeNegocio.Cuentas.ValidarRegistroDeCuenta;
using BancoLosPatitos.LogicaDeNegocio.Cuentas.VincularCuenta;
using BancoLosPatitos.UI.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security;
using System;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace BancoLosPatitos.UI.Controllers
{
    public class CuentaController : ControladorBase
    {
        private const string MensajeDeCredencialesIncorrectas = "Correo o contraseña incorrectos.";

        private readonly ApplicationDbContext _contextoDeCuentas;
        private readonly UserManager<ApplicationUser> _administradorDeCuentas;
        private readonly IValidarInicioDeSesionLN _validarInicioDeSesion;
        private readonly IValidarIngresoDeCajeroLN _validarIngresoDeCajero;
        private readonly IValidarRegistroDeCuentaLN _validarRegistroDeCuenta;
        private readonly IVincularCuentaLN _vincularCuenta;

        public CuentaController()
        {
            _contextoDeCuentas = new ApplicationDbContext();
            _administradorDeCuentas = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(_contextoDeCuentas));

            // El correo es el nombre de usuario, por eso se permiten caracteres como guiones o signos de más.
            _administradorDeCuentas.UserValidator = new UserValidator<ApplicationUser>(_administradorDeCuentas)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };

            _validarInicioDeSesion = new ValidarInicioDeSesionLN();
            _validarIngresoDeCajero = new ValidarIngresoDeCajeroLN();
            _validarRegistroDeCuenta = new ValidarRegistroDeCuentaLN();
            _vincularCuenta = new VincularCuentaLN();
        }

        protected override string TablaDeEvento
        {
            get { return TablasDeEvento.AspNetUsers; }
        }

        private IAuthenticationManager Autenticacion
        {
            get { return HttpContext.GetOwinContext().Authentication; }
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult IniciarSesion(string returnUrl)
        {
            if (Request.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            // Muestra la confirmación que deja Registrar al redirigir aquí.
            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.ReturnUrl = returnUrl;

            return View(new InicioDeSesionDto());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IniciarSesion(InicioDeSesionDto inicioDeSesion, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            try
            {
                _validarInicioDeSesion.Validar(inicioDeSesion);

                ApplicationUser cuenta = _administradorDeCuentas.Find(inicioDeSesion.CorreoElectronico.Trim(), inicioDeSesion.Contrasena);

                if (cuenta == null)
                {
                    ViewBag.Error = MensajeDeCredencialesIncorrectas;

                    return View(inicioDeSesion);
                }

                if (_administradorDeCuentas.IsInRole(cuenta.Id, RolesDelSistema.Cajero))
                {
                    _validarIngresoDeCajero.Validar(Guid.Parse(cuenta.Id));
                }

                ClaimsIdentity identidad = _administradorDeCuentas.CreateIdentity(cuenta, DefaultAuthenticationTypes.ApplicationCookie);
                Autenticacion.SignIn(new AuthenticationProperties { IsPersistent = false }, identidad);

                return RedirigirDespuesDeIniciarSesion(returnUrl);
            }
            catch (ReglaDeNegocioException ex)
            {
                ViewBag.Error = ex.Message;

                return View(inicioDeSesion);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);
                ViewBag.Error = MensajeDeErrorInesperado;

                return View(inicioDeSesion);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Registrar()
        {
            return View(new RegistroDeCuentaDto());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registrar(RegistroDeCuentaDto registro)
        {
            try
            {
                UsuarioDto usuarioPorVincular = _validarRegistroDeCuenta.Validar(registro);

                string correo = registro.CorreoElectronico.Trim();
                var cuenta = new ApplicationUser { UserName = correo, Email = correo };

                IdentityResult resultado = _administradorDeCuentas.Create(cuenta, registro.Contrasena);

                if (!resultado.Succeeded)
                {
                    ViewBag.Error = string.Join(" ", resultado.Errors);

                    return View(registro);
                }

                AsignarRolYVincular(cuenta, registro.Rol, usuarioPorVincular);
                TempData["Mensaje"] = "Se creó la cuenta " + correo + ". Ya puede iniciar sesión.";

                return RedirectToAction("IniciarSesion");
            }
            catch (ReglaDeNegocioException ex)
            {
                ViewBag.Error = ex.Message;

                return View(registro);
            }
            catch (Exception ex)
            {
                RegistrarError(ex);
                ViewBag.Error = MensajeDeErrorInesperado;

                return View(registro);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CerrarSesion()
        {
            Autenticacion.SignOut(DefaultAuthenticationTypes.ApplicationCookie);

            return RedirectToAction("IniciarSesion");
        }

        [HttpGet]
        public ActionResult AccesoDenegado()
        {
            return View();
        }

        // Sin rol o sin vínculo la cuenta no sirve, así que se elimina para que pueda registrarse de nuevo.
        private void AsignarRolYVincular(ApplicationUser cuenta, string rol, UsuarioDto usuarioPorVincular)
        {
            try
            {
                IdentityResult resultadoDelRol = _administradorDeCuentas.AddToRole(cuenta.Id, rol);

                if (!resultadoDelRol.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", resultadoDelRol.Errors));
                }

                if (usuarioPorVincular != null)
                {
                    _vincularCuenta.Vincular(usuarioPorVincular.IdUsuario, Guid.Parse(cuenta.Id));
                }
            }
            catch
            {
                _administradorDeCuentas.Delete(cuenta);
                throw;
            }
        }

        // Solo regresa a direcciones del mismo sitio para evitar redirecciones hacia páginas externas.
        private ActionResult RedirigirDespuesDeIniciarSesion(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _administradorDeCuentas.Dispose();
                _contextoDeCuentas.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
