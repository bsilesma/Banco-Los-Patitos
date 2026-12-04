using BancoLosPatitos.API.Seguridad;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Jwt;
using Owin;

[assembly: OwinStartup(typeof(BancoLosPatitos.API.Startup))]

namespace BancoLosPatitos.API
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // En cada petición revisa la firma, el emisor, la audiencia y el vencimiento del token.
            app.UseJwtBearerAuthentication(new JwtBearerAuthenticationOptions
            {
                AuthenticationMode = AuthenticationMode.Active,
                TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = ConfiguracionDelToken.Emisor,
                    ValidAudience = ConfiguracionDelToken.Audiencia,
                    IssuerSigningKey = ConfiguracionDelToken.CrearClave(),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true
                }
            });
        }
    }
}
