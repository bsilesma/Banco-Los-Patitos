using BancoLosPatitos.Abstracciones.Excepciones;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Comercios.ValidarAccesoAlApi;
using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using BancoLosPatitos.AccesoADatos.Contexto;
using BancoLosPatitos.LogicaDeNegocio.Configuraciones;
using System.Linq;

namespace BancoLosPatitos.LogicaDeNegocio.Comercios.ValidarAccesoAlApi
{
    public class ValidarAccesoAlApiLN : IValidarAccesoAlApiLN
    {
        public void Validar(int idComercio)
        {
            using (var contexto = new BancoLosPatitosContext())
            {
                var comercio = contexto.Comercios
                    .FirstOrDefault(x => x.IdComercio == idComercio);

                if (comercio == null)
                {
                    throw new ReglaDeNegocioException("No existe un comercio con el id " + idComercio + ".");
                }

                ValidadorDeSincronizacion.Validar(contexto, comercio, OrigenDeSincronizacion.Externa);
            }
        }
    }
}
