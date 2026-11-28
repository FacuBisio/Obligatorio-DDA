namespace ComplejoDeportivo.Application.Notificaciones
{
    public interface IObservadorReserva
    {
        Task Actualizar(EventoReserva evento);
    }
}