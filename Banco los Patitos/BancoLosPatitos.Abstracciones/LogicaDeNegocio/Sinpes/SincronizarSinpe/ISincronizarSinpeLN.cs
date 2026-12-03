namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe
{
    public interface ISincronizarSinpeLN
    {
        // Solo sincroniza el SINPE si llegó a una caja del comercio indicado.
        void Sincronizar(int idSinpe, int idComercio);
    }
}
