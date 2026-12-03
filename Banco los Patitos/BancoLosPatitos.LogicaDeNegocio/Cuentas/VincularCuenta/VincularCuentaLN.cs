using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.VincularCuenta;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.AccesoADatos.Contexto;
using BancoLosPatitos.AccesoADatos.Entidades;
using BancoLosPatitos.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.LogicaDeNegocio.Usuarios;
using System;
using System.Linq;

namespace BancoLosPatitos.LogicaDeNegocio.Cuentas.VincularCuenta
{
    public class VincularCuentaLN : IVincularCuentaLN
    {
        public void Vincular(int idUsuario, Guid idNetUser)
        {
            using (var contexto = new BancoLosPatitosContext())
            using (var transaccion = contexto.Database.BeginTransaction())
            {
                try
                {
                    Usuario existente = contexto.Usuarios
                        .FirstOrDefault(x => x.IdUsuario == idUsuario);

                    if (existente == null)
                    {
                        throw new ReglaDeNegocioException("El usuario que intenta vincular no existe.");
                    }

                    // Se revisa de nuevo por si otra cuenta se vinculó después de la validación.
                    if (existente.IdNetUser != null)
                    {
                        throw new ReglaDeNegocioException("El usuario ya tiene una cuenta registrada.");
                    }

                    Usuario anterior = CopiadorDeUsuario.Copiar(existente);

                    existente.IdNetUser = idNetUser;
                    existente.FechaDeModificacion = DateTime.Now;

                    contexto.SaveChanges();

                    IRegistrarEventoLN bitacora = new RegistrarEventoLN(contexto);
                    bitacora.Registrar(new EventoBitacoraDto
                    {
                        TablaDeEvento = TablasDeEvento.Usuarios,
                        TipoDeEvento = TiposDeEvento.Editar,
                        DescripcionDeEvento = "Se vinculó la cuenta del sistema al usuario " + existente.Nombres + " " + existente.PrimerApellido + ".",
                        DatosAnteriores = anterior,
                        DatosPosteriores = existente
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
    }
}
