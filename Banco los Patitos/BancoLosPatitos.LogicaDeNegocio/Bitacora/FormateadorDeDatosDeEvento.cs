using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace BancoLosPatitos.LogicaDeNegocio.Bitacora
{
    // Convierte el JSON de la bitácora en líneas legibles para la vista tipo factura.
    internal static class FormateadorDeDatosDeEvento
    {
        private const string FormatoDeFecha = "dd/MM/yyyy hh:mm:ss tt";
        private const string FormatoDeMonto = "N2";
        private const string SinValor = "Sin valor";
        private const string CampoEstado = "Estado";

        // Nombres en prosa de las columnas de todas las tablas del sistema.
        private static readonly Dictionary<string, string> NombresDeCampos = new Dictionary<string, string>
        {
            { "IdComercio", "Id del comercio" },
            { "IdCaja", "Id de la caja" },
            { "IdSinpe", "Id del SINPE" },
            { "IdConfiguracion", "Id de la configuración" },
            { "IdUsuario", "Id del usuario" },
            { "IdNetUser", "Id de usuario .NET" },
            { "IdReporte", "Id del reporte" },
            { "Identificacion", "Identificación" },
            { "TipoIdentificacion", "Tipo de identificación" },
            { "Nombre", "Nombre" },
            { "Nombres", "Nombres" },
            { "PrimerApellido", "Primer apellido" },
            { "SegundoApellido", "Segundo apellido" },
            { "TipoDeComercio", "Tipo de comercio" },
            { "Telefono", "Teléfono" },
            { "CorreoElectronico", "Correo electrónico" },
            { "Direccion", "Dirección" },
            { "Descripcion", "Descripción" },
            { "TelefonoSINPE", "Teléfono SINPE" },
            { "TelefonoOrigen", "Teléfono origen" },
            { "NombreOrigen", "Nombre origen" },
            { "TelefonoDestinatario", "Teléfono destinatario" },
            { "NombreDestinatario", "Nombre destinatario" },
            { "Monto", "Monto" },
            { "TipoConfiguracion", "Tipo de configuración" },
            { "Comision", "Comisión" },
            { "CantidadDeCajas", "Cantidad de cajas" },
            { "MontoTotalRecaudado", "Monto total recaudado" },
            { "CantidadDeSINPES", "Cantidad de SINPES" },
            { "MontoTotalComision", "Monto total de comisión" },
            { "FechaDelReporte", "Fecha del reporte" },
            { "FechaDeRegistro", "Fecha de registro" },
            { "FechaDeModificacion", "Fecha de modificación" },
            { "Estado", "Estado" }
        };

        public static void Formatear(EventoRegistradoDto evento)
        {
            try
            {
                JObject anteriores = Leer(evento.DatosAnteriores);
                JObject posteriores = Leer(evento.DatosPosteriores);

                evento.Campos = CrearCampos(anteriores, posteriores, evento.TablaDeEvento);
                evento.DatosLegibles = true;
            }
            catch (Exception ex) when (ex is JsonException || ex is InvalidCastException || ex is FormatException || ex is OverflowException)
            {
                // Un JSON dañado no debe romper la bitácora; la vista lo muestra tal como se guardó.
                evento.Campos = new List<CampoDeEventoDto>();
                evento.DatosLegibles = false;
            }
        }

        private static JObject Leer(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            using (var lector = new JsonTextReader(new StringReader(json)))
            {
                // Las fechas se leen con la hora tal como se guardó y los montos sin perder decimales.
                lector.DateParseHandling = DateParseHandling.DateTimeOffset;
                lector.FloatParseHandling = FloatParseHandling.Decimal;

                return JObject.Load(lector);
            }
        }

        private static List<CampoDeEventoDto> CrearCampos(JObject anteriores, JObject posteriores, string tablaDeEvento)
        {
            var campos = new List<CampoDeEventoDto>();
            bool hayDosLados = anteriores != null && posteriores != null;

            foreach (string nombre in NombresDe(anteriores).Union(NombresDe(posteriores)))
            {
                JToken valorAnterior = anteriores == null ? null : anteriores[nombre];
                JToken valorPosterior = posteriores == null ? null : posteriores[nombre];

                campos.Add(new CampoDeEventoDto
                {
                    NombreDelCampo = TraducirNombre(nombre),
                    ValorAnterior = FormatearValor(nombre, valorAnterior, tablaDeEvento),
                    ValorPosterior = FormatearValor(nombre, valorPosterior, tablaDeEvento),
                    Cambio = hayDosLados && !JToken.DeepEquals(valorAnterior, valorPosterior)
                });
            }

            return campos;
        }

        private static IEnumerable<string> NombresDe(JObject datos)
        {
            return datos == null
                ? Enumerable.Empty<string>()
                : datos.Properties().Select(x => x.Name);
        }

        private static string TraducirNombre(string nombre)
        {
            string nombreEnProsa;

            if (NombresDeCampos.TryGetValue(nombre, out nombreEnProsa))
            {
                return nombreEnProsa;
            }

            // Respaldo para campos fuera de la lista: separa por mayúsculas y conserva las siglas.
            string[] palabras = Regex.Replace(nombre, "(?<=[a-z])(?=[A-Z])", " ").Split(' ');

            for (int i = 1; i < palabras.Length; i++)
            {
                if (palabras[i] != palabras[i].ToUpperInvariant())
                {
                    palabras[i] = palabras[i].ToLowerInvariant();
                }
            }

            return string.Join(" ", palabras);
        }

        private static string FormatearValor(string nombre, JToken valor, string tablaDeEvento)
        {
            // Un campo que no existe en ese lado del evento no se muestra.
            if (valor == null)
            {
                return null;
            }

            switch (valor.Type)
            {
                case JTokenType.Null:
                    return SinValor;
                case JTokenType.Date:
                    return ((DateTimeOffset)valor).DateTime.ToString(FormatoDeFecha);
                case JTokenType.Float:
                    return ((decimal)valor).ToString(FormatoDeMonto);
                case JTokenType.Boolean:
                    return FormatearBooleano(nombre, (bool)valor, tablaDeEvento);
                case JTokenType.Integer:
                    return FormatearEntero(nombre, (int)valor);
                default:
                    string texto = valor.ToString();
                    return string.IsNullOrWhiteSpace(texto) ? SinValor : texto;
            }
        }

        private static string FormatearBooleano(string nombre, bool valor, string tablaDeEvento)
        {
            if (nombre != CampoEstado)
            {
                return valor ? "Sí" : "No";
            }

            // En SINPE el estado indica si se sincronizó; en las demás tablas, si el registro está activo.
            if (tablaDeEvento == TablasDeEvento.Sinpe)
            {
                return valor ? "Sincronizado" : "No sincronizado";
            }

            return valor ? "Activo" : "Inactivo";
        }

        // Reutiliza los textos en prosa de los DTO para no repetir las mismas listas aquí.
        private static string FormatearEntero(string nombre, int valor)
        {
            switch (nombre)
            {
                case "TipoConfiguracion":
                    return valor + " – " + new ConfiguracionDto { TipoConfiguracion = valor }.TipoConfiguracionTexto;
                case "TipoDeComercio":
                    return valor + " – " + new ComercioDto { TipoDeComercio = valor }.TipoDeComercioTexto;
                case "TipoIdentificacion":
                    return valor + " – " + new ComercioDto { TipoIdentificacion = valor }.TipoIdentificacionTexto;
                case "Comision":
                    return valor + " %";
                default:
                    return valor.ToString();
            }
        }
    }
}
