using BancoLosPatitos.Abstracciones.ModelosParaUI;

namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas.ValidarRegistroDeCuenta
{
    public interface IValidarRegistroDeCuentaLN
    {
        // Devuelve el usuario del comercio que se va a vincular si el rol es Cajero; null si es Administrador.
        UsuarioDto Validar(RegistroDeCuentaDto registro);
    }
}
