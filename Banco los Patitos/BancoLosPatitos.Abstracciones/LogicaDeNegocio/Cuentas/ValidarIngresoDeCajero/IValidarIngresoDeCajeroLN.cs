using System;

namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarIngresoDeCajero
{
    public interface IValidarIngresoDeCajeroLN
    {
        void Validar(Guid idNetUser);
    }
}
