using ComplejoDeportivo.Application.Notificaciones;
using Microsoft.Extensions.Logging;

namespace ComplejoDeportivo.Infrastructure.Notificaciones
{
    public class NotificadorEmailSimulado : IObservadorReserva
    {
        private readonly ILogger<NotificadorEmailSimulado> _logger;

        public NotificadorEmailSimulado(ILogger<NotificadorEmailSimulado> logger)
        {
            _logger = logger;
        }

        public Task Actualizar(EventoReserva evento)
        {
            _logger.LogInformation(
                "[EMAIL -> {Email}] Asunto: Reserva #{ReservaId} {TipoEvento}. Estimado/a {Socio}, su reserva en {Espacio} para el {Fecha:dd/MM/yyyy} a las {Hora} se encuentra en estado {Estado}.",
                evento.SocioEmail,
                evento.ReservaId,
                evento.TipoEvento,
                evento.SocioNombre,
                evento.EspacioNombre,
                evento.Fecha,
                evento.HoraInicio,
                evento.EstadoActual);

            return Task.CompletedTask;
        }
    }
}