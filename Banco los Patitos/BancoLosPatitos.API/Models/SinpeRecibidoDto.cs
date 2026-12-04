namespace BancoLosPatitos.API.Models
{
    // El nombre del destinatario no se recibe: se toma del comercio dueño de la caja, igual que en la web.
    public class SinpeRecibidoDto
    {
        public string TelefonoOrigen { get; set; }
        public string NombreOrigen { get; set; }
        public string TelefonoDestinatario { get; set; }
        public decimal? Monto { get; set; }
        public string Descripcion { get; set; }
    }
}
