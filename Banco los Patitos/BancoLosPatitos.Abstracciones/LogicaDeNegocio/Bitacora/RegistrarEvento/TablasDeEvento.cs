namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarEvento
{
    public static class TablasDeEvento
    {
        public const string Comercios = "Comercios";
        public const string Cajas = "Cajas";
        public const string Sinpe = "Sinpe";
        public const string Configuraciones = "Configuraciones";
        public const string Usuarios = "Usuarios";
        public const string ReportesMensuales = "ReportesMensuales";
        public const string Bitacora = "Bitacora";
        public const string AspNetUsers = "AspNetUsers";

        // Errores que ocurren fuera de un controller y llegan a Application_Error.
        public const string Aplicacion = "Aplicacion";
    }
}
