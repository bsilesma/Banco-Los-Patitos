using Microsoft.IdentityModel.Tokens;
using System.Configuration;
using System.Globalization;
using System.Text;

namespace BancoLosPatitos.API.Seguridad
{
    // Lee del Web.config los datos del token para que la clave no quede escrita en el código.
    public static class ConfiguracionDelToken
    {
        public static string Emisor
        {
            get { return Leer("Jwt:Emisor"); }
        }

        public static string Audiencia
        {
            get { return Leer("Jwt:Audiencia"); }
        }

        public static int MinutosDeVigencia
        {
            get { return int.Parse(Leer("Jwt:MinutosDeVigencia"), CultureInfo.InvariantCulture); }
        }

        // HS256 exige una clave de al menos 256 bits (32 caracteres en UTF-8).
        public static SymmetricSecurityKey CrearClave()
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Leer("Jwt:Clave")));
        }

        private static string Leer(string llave)
        {
            string valor = ConfigurationManager.AppSettings[llave];

            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ConfigurationErrorsException("Falta el valor " + llave + " en el Web.config del API.");
            }

            return valor;
        }
    }
}
