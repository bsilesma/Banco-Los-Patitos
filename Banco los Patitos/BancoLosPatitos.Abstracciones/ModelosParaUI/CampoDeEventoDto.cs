namespace BancoLosPatitos.Abstracciones.ModelosParaUI
{
    // Una línea del detalle de un evento: el campo y sus valores antes y después.
    public class CampoDeEventoDto
    {
        public string NombreDelCampo { get; set; }
        public string ValorAnterior { get; set; }
        public string ValorPosterior { get; set; }
        public bool Cambio { get; set; }
    }
}
