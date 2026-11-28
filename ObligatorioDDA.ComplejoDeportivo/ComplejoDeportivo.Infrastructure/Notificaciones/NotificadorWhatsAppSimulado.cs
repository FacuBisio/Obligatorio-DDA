using ComplejoDeportivo.Application.Notificaciones;
using Microsoft.Extensions.Logging;

namespace ComplejoDeportivo.Infrastructure.Notificaciones
{
    public class NotificadorWhatsAppSimulado : IObservadorReserva
    {
        private readonly ILogger<NotificadorWhatsAppSimulado> _logger;

        public NotificadorWhatsAppSimulado(ILogger<NotificadorWhatsAppSimulado> logger)
        {
            _logger = logger;
        }

        public Task Actualizar(EventoReserva evento)
        {
            _logger.LogInformation(
                "[WHATSAPP -> {Socio}] Reserva #{ReservaId} ({TipoEvento}): {Espacio} el {Fecha:dd/MM/yyyy} {Hora}. Estado: {Estado}.",
                evento.SocioNombre,
                evento.ReservaId,
                evento.TipoEvento,
                evento.EspacioNombre,
                evento.Fecha,
                evento.HoraInicio,
                evento.EstadoActual);

            return Task.CompletedTask;
        }
    }
}