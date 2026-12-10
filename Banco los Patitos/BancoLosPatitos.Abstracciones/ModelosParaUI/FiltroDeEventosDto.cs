using System;

namespace BancoLosPatitos.Abstracciones.ModelosParaUI
{
    public class FiltroDeEventosDto
    {
        public string Tabla { get; set; }
        public string Tipo { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
    }
}
