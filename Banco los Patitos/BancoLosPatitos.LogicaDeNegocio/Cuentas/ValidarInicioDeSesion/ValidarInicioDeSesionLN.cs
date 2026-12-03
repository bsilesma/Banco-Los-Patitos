using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarInicioDeSesion;
using BancoLosPatitos.Abstracciones.ModelosParaUI;

namespace BancoLosPatitos.LogicaDeNegocio.Cuentas.ValidarInicioDeSesion
{
    public class ValidarInicioDeSesionLN : IValidarInicioDeSesionLN
    {
        public void Validar(InicioDeSesionDto inicioDeSesion)
        {
            ValidadorDeCuenta.ValidarInicioDeSesion(inicioDeSesion);
        }
    }
}
