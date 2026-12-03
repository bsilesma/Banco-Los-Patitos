using System;

namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.VincularCuenta
{
    public interface IVincularCuentaLN
    {
        void Vincular(int idUsuario, Guid idNetUser);
    }
}
