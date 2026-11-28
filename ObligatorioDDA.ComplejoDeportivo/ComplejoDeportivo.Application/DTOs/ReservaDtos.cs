using ComplejoDeportivo.Domain.Enums;

namespace ComplejoDeportivo.Application.DTOs
{
    public class CrearReservaDto
    {
        public int SocioId { get; set; }
        public int EspacioId { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public int DuracionHoras { get; set; }
    }

    public class CancelarReservaDto
    {
        public decimal PorcentajeReintegroMenos24Hs { get; set; } = 50m;
    }

    public class ReservaDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public int DuracionHoras { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoReintegrado { get; set; }
        public EstadoReserva Estado { get; set; }
        public int SocioId { get; set; }
        public string SocioNombre { get; set; } = string.Empty;
        public int EspacioId { get; set; }
        public string EspacioNombre { get; set; } = string.Empty;
    }
}