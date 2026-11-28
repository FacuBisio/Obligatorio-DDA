using ComplejoDeportivo.Application.Notificaciones;
using Microsoft.Extensions.Logging;

namespace ComplejoDeportivo.Infrastructure.Notificaciones
{
    public class NotificadorLog : IObservadorReserva
    {
        private readonly ILogger<NotificadorLog> _logger;

        public NotificadorLog(ILogger<NotificadorLog> logger)
        {
            _logger = logger;
        }

        public Task Actualizar(EventoReserva evento)
        {
            _logger.LogInformation(
                "[NOTIFICACIÓN - {TipoEvento}] Reserva #{ReservaId} | Socio: {Socio} ({Email}) | Espacio: {Espacio} | Fecha: {Fecha:dd/MM/yyyy} {Hora} ({Duracion}h) | Estado: {Estado} | Total: ${Total} | Reintegro: ${Reintegro}",
                evento.TipoEvento,
                evento.ReservaId,
                evento.SocioNombre,
                evento.SocioEmail,
                evento.EspacioNombre,
                evento.Fecha,
                evento.HoraInicio,
                evento.DuracionHoras,
                evento.EstadoActual,
                evento.MontoTotal,
                evento.MontoReintegrado);

            return Task.CompletedTask;
        }
    }
}