using System.Text;
using ComplejoDeportivo.Domain.Enums;
using ComplejoDeportivo.Domain.Repositories;

namespace ComplejoDeportivo.Application.Informes
{
    public abstract class GeneradorInformeOcupacion
    {
        private readonly IUnitOfWork _unitOfWork;

        protected GeneradorInformeOcupacion(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Método plantilla (Template Method) con la secuencia invariante
        public async Task<string> GenerarInforme(DateTime desde, DateTime hasta)
        {
            var reservas = await _unitOfWork.ReservaRepository.ObtenerPorRangoFechas(desde, hasta);

            var validas = reservas
                .Where(r => r.Estado == EstadoReserva.Confirmada || r.Estado == EstadoReserva.Finalizada)
                .ToList();

            var resumenes = validas
                .GroupBy(r => new { r.EspacioId, Nombre = r.Espacio?.Nombre ?? $"Espacio #{r.EspacioId}" })
                .Select(g => new ResumenEspacioDto
                {
                    EspacioId = g.Key.EspacioId,
                    NombreEspacio = g.Key.Nombre,
                    CantidadReservas = g.Count(),
                    HorasReservadas = g.Sum(x => x.DuracionHoras),
                    TotalRecaudado = g.Sum(x => x.MontoTotal)
                })
                .OrderByDescending(x => x.TotalRecaudado)
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine(FormatearEncabezado(desde, hasta));

            foreach (var item in resumenes)
            {
                sb.AppendLine(FormatearDetalleEspacio(item));
            }

            int totalHoras = resumenes.Sum(x => x.HorasReservadas);
            decimal totalRecaudado = resumenes.Sum(x => x.TotalRecaudado);
            sb.AppendLine(FormatearPie(totalHoras, totalRecaudado));

            return sb.ToString();
        }

        // Pasos primitivos abstractos que implementan las subclases
        protected abstract string FormatearEncabezado(DateTime desde, DateTime hasta);
        protected abstract string FormatearDetalleEspacio(ResumenEspacioDto detalle);
        protected abstract string FormatearPie(int totalHoras, decimal totalRecaudado);
    }
}