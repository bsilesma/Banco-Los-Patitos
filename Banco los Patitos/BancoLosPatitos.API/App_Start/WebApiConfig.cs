using System.Web.Http;

namespace BancoLosPatitos.API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // El API solo reconoce el token Bearer; ignora cualquier otra autenticación del servidor.
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter("Bearer"));

            // Todas las respuestas salen en JSON.
            config.Formatters.Remove(config.Formatters.XmlFormatter);

            config.MapHttpAttributeRoutes();

            // Va después de las rutas por atributo: solo recibe las direcciones que ninguna de ellas reconoce.
            config.Routes.MapHttpRoute(
                name: "RutaNoEncontrada",
                routeTemplate: "{*ruta}",
                defaults: new { controller = "RutaNoEncontrada", action = "Responder" });
        }
    }
}
