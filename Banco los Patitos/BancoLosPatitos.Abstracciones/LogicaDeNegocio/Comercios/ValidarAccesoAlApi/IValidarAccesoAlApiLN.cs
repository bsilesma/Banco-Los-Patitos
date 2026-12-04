namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Comercios.ValidarAccesoAlApi
{
    public interface IValidarAccesoAlApiLN
    {
        // Solo pasa si el comercio está activo y su configuración activa es Externa o Ambas.
        void Validar(int idComercio);
    }
}
