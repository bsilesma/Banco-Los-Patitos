namespace BancoLosPatitos.API.Models
{
    // Formato estándar de respuesta del API: si la operación salió bien y qué ocurrió.
    public class RespuestaApiDto
    {
        public bool EsValido { get; set; }
        public string Mensaje { get; set; }
    }
}
