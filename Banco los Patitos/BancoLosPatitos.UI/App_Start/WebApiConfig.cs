using System.Web.Http;

namespace BancoLosPatitos.UI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new
                {
                    id = RouteParameter.Optional
                }
            );

            // Las respuestas salen solo en JSON.
            config.Formatters.Remove(
                config.Formatters.XmlFormatter
            );
        }
    }
}
