using ComplejoDeportivo.Domain.Enums;

namespace ComplejoDeportivo.Application.Notificaciones
{
    public class EventoReserva
    {
        public int ReservaId { get; set; }
        public string SocioNombre { get; set; } = string.Empty;
        public string SocioEmail { get; set; } = string.Empty;
        public string EspacioNombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public int DuracionHoras { get; set; }
        public EstadoReserva EstadoActual { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoReintegrado { get; set; }
        public string TipoEvento { get; set; } = string.Empty; // "Creada", "Confirmada", "Cancelada", "Vencida"
    }
}