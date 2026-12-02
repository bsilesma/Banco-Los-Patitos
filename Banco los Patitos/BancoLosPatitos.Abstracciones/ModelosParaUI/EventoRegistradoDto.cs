using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BancoLosPatitos.Abstracciones.ModelosParaUI
{
    public class EventoRegistradoDto
    {
        private const int LargoDeTextoCorto = 40;
        private const string ValorSinDatos = "N/A";

        public EventoRegistradoDto()
        {
            Campos = new List<CampoDeEventoDto>();
            DatosLegibles = true;
        }

        public int IdEvento { get; set; }
        public string TablaDeEvento { get; set; }
        public string TipoDeEvento { get; set; }
        public DateTime FechaDeEvento { get; set; }
        public string DescripcionDeEvento { get; set; }
        public string StackTrace { get; set; }
        public string DatosAnteriores { get; set; }
        public string DatosPosteriores { get; set; }

        // Líneas del detalle tipo factura; las llena la lógica de negocio a partir del JSON.
        public List<CampoDeEventoDto> Campos { get; set; }

        // Es falso cuando el JSON guardado no se pudo leer y hay que mostrarlo tal cual.
        public bool DatosLegibles { get; set; }

        public string DescripcionCorta
        {
            get { return Recortar(DescripcionDeEvento); }
        }

        public string StackTraceCorto
        {
            get { return Recortar(StackTrace); }
        }

        public bool EsError
        {
            get { return TipoDeEvento == TiposDeEvento.Error; }
        }

        public bool TieneStackTrace
        {
            get { return !string.IsNullOrWhiteSpace(StackTrace) && StackTrace != ValorSinDatos; }
        }

        public bool TieneDatosAnteriores
        {
            get { return !string.IsNullOrWhiteSpace(DatosAnteriores); }
        }

        public bool TieneDatosPosteriores
        {
            get { return !string.IsNullOrWhiteSpace(DatosPosteriores); }
        }

        public bool TieneDatos
        {
            get { return TieneDatosAnteriores || TieneDatosPosteriores; }
        }

        public bool TieneCambios
        {
            get { return Campos.Any(x => x.Cambio); }
        }

        // Un evento Registrar solo guarda datos anteriores, así que la columna no es un "antes".
        public string TituloDeDatosAnteriores
        {
            get { return TieneDatosPosteriores ? "Antes" : "Datos registrados"; }
        }

        public string ResumenDeDatosAnteriores
        {
            get { return Resumir(TieneDatosAnteriores, Campos.Count(x => x.ValorAnterior != null)); }
        }

        public string ResumenDeDatosPosteriores
        {
            get { return Resumir(TieneDatosPosteriores, Campos.Count(x => x.ValorPosterior != null)); }
        }

        private string Resumir(bool tieneDatos, int cantidadDeCampos)
        {
            if (!tieneDatos)
            {
                return "Sin datos";
            }

            if (!DatosLegibles || cantidadDeCampos == 0)
            {
                return "Ver datos";
            }

            return cantidadDeCampos == 1 ? "1 campo" : cantidadDeCampos + " campos";
        }

        // La lista muestra solo los primeros 40 caracteres; el detalle muestra el texto completo.
        private static string Recortar(string texto)
        {
            if (string.IsNullOrEmpty(texto) || texto.Length <= LargoDeTextoCorto)
            {
                return texto;
            }

            return texto.Substring(0, LargoDeTextoCorto) + "…";
        }
    }
}
