using System;

namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarIngresoDeCajero
{
    public interface IValidarIngresoDeCajeroLN
    {
        // Devuelve el comercio del cajero si su usuario y su comercio siguen activos.
        int Validar(Guid idNetUser);
    }
}
