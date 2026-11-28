using ComplejoDeportivo.Domain.Repositories;

namespace ComplejoDeportivo.Application.Informes
{
    public class InformeOcupacionCsv : GeneradorInformeOcupacion
    {
        public InformeOcupacionCsv(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        protected override string FormatearEncabezado(DateTime desde, DateTime hasta)
        {
            return $"Periodo,{desde:yyyy-MM-dd},{hasta:yyyy-MM-dd}\nEspacioId,Espacio,CantidadReservas,HorasReservadas,TotalRecaudado";
        }

        protected override string FormatearDetalleEspacio(ResumenEspacioDto detalle)
        {
            return $"{detalle.EspacioId},\"{detalle.NombreEspacio}\",{detalle.CantidadReservas},{detalle.HorasReservadas},{detalle.TotalRecaudado:F2}";
        }

        protected override string FormatearPie(int totalHoras, decimal totalRecaudado)
        {
            return $"TOTAL,,,{totalHoras},{totalRecaudado:F2}";
        }
    }
}