namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe
{
    public interface ISincronizarSinpeLN
    {
        // Solo sincroniza si el SINPE llegó a una caja del comercio indicado y su configuración permite ese origen.
        void Sincronizar(int idSinpe, int idComercio, OrigenDeSincronizacion origen);

        // Indica si la caja puede sincronizar desde ese origen, para mostrar u ocultar la acción.
        bool PuedeSincronizar(int idCaja, OrigenDeSincronizacion origen);
    }
}
