using BancoLosPatitos.Abstracciones.ModelosParaUI;

namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarInicioDeSesion
{
    public interface IValidarInicioDeSesionLN
    {
        void Validar(InicioDeSesionDto inicioDeSesion);
    }
}
