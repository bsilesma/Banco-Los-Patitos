using Microsoft.IdentityModel.Tokens;
using System;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BancoLosPatitos.API.Seguridad
{
    public static class GeneradorDeToken
    {
        public const string ClaimIdComercio = "IdComercio";

        // El token lleva solo el IdComercio: el contenido se puede leer, aunque no modificar sin la clave.
        public static string Generar(int idComercio)
        {
            var claims = new[]
            {
                new Claim(ClaimIdComercio, idComercio.ToString(CultureInfo.InvariantCulture))
            };

            var token = new JwtSecurityToken(
                issuer: ConfiguracionDelToken.Emisor,
                audience: ConfiguracionDelToken.Audiencia,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(ConfiguracionDelToken.MinutosDeVigencia),
                signingCredentials: new SigningCredentials(ConfiguracionDelToken.CrearClave(), SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
