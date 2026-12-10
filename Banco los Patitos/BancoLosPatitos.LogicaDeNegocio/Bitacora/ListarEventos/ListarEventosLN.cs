using BancoLosPatitos.Abstracciones.LogicaDeNegocio.Bitacora.ListarEventos;
using BancoLosPatitos.Abstracciones.ModelosParaUI;
using BancoLosPatitos.AccesoADatos.Contexto;
using BancoLosPatitos.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BancoLosPatitos.LogicaDeNegocio.Bitacora.ListarEventos
{
    public class ListarEventosLN : IListarEventosLN
    {
        private const int EventosPorPagina = 10;

        // El tipo datetime de SQL Server no admite fechas anteriores a este año.
        private const int PrimerAnioValido = 1753;

        public PaginaDeEventosDto ObtenerPagina(int pagina, FiltroDeEventosDto filtro)
        {
            using (var contexto = new BancoLosPatitosContext())
            {
                IQueryable<BitacoraEvento> consulta = Filtrar(contexto.BitacoraEventos, filtro);
                int totalDeEventos = consulta.Count();
                int totalDePaginas = Math.Max(1, (totalDeEventos + EventosPorPagina - 1) / EventosPorPagina);

                // Una página fuera de rango se ajusta a la primera o a la última.
                int paginaActual = Math.Min(Math.Max(pagina, 1), totalDePaginas);

                List<EventoRegistradoDto> eventos = consulta
                    .OrderByDescending(x => x.FechaDeEvento)
                    .ThenByDescending(x => x.IdEvento)
                    .Skip((paginaActual - 1) * EventosPorPagina)
                    .Take(EventosPorPagina)
                    .Select(x => new EventoRegistradoDto
                    {
                        IdEvento = x.IdEvento,
                        TablaDeEvento = x.TablaDeEvento,
                        TipoDeEvento = x.TipoDeEvento,
                        FechaDeEvento = x.FechaDeEvento,
                        DescripcionDeEvento = x.DescripcionDeEvento,
                        StackTrace = x.StackTrace,
                        DatosAnteriores = x.DatosAnteriores,
                        DatosPosteriores = x.DatosPosteriores
                    })
                    .ToList();

                // Se formatea en memoria porque EF no puede traducir esta conversión a SQL.
                foreach (EventoRegistradoDto evento in eventos)
                {
                    FormateadorDeDatosDeEvento.Formatear(evento);
                }

                return new PaginaDeEventosDto
                {
                    Eventos = eventos,
                    PaginaActual = paginaActual,
                    TotalDePaginas = totalDePaginas,
                    TotalDeEventos = totalDeEventos,
                    Filtro = filtro
                };
            }
        }

        private static IQueryable<BitacoraEvento> Filtrar(IQueryable<BitacoraEvento> consulta, FiltroDeEventosDto filtro)
        {
            if (!string.IsNullOrWhiteSpace(filtro.Tabla))
            {
                consulta = consulta.Where(x => x.TablaDeEvento == filtro.Tabla);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Tipo))
            {
                consulta = consulta.Where(x => x.TipoDeEvento == filtro.Tipo);
            }

            if (filtro.Desde.HasValue && filtro.Desde.Value.Year >= PrimerAnioValido)
            {
                DateTime inicio = filtro.Desde.Value.Date;
                consulta = consulta.Where(x => x.FechaDeEvento >= inicio);
            }

            if (filtro.Hasta.HasValue && filtro.Hasta.Value.Year >= PrimerAnioValido
                && filtro.Hasta.Value.Date < DateTime.MaxValue.Date)
            {
                // Se compara contra el día siguiente para incluir todo el último día.
                DateTime limite = filtro.Hasta.Value.Date.AddDays(1);
                consulta = consulta.Where(x => x.FechaDeEvento < limite);
            }

            return consulta;
        }
    }
}
