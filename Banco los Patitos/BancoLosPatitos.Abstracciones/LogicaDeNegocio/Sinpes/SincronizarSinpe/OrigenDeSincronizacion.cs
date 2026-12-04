namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe
{
    // Desde dónde se sincroniza: la aplicación web (Plataforma) o el API que consume cada comercio (Externa).
    public enum OrigenDeSincronizacion
    {
        Plataforma,
        Externa
    }
}
