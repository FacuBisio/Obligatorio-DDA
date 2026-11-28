using ComplejoDeportivo.Application.Abstracciones;
using ComplejoDeportivo.Application.Dtos;
using ComplejoDeportivo.Application.DTOs;
using ComplejoDeportivo.Application.Notificaciones;
using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Excepciones;
using ComplejoDeportivo.Domain.Repositories;
using ComplejoDeportivo.DomainServices;

namespace ComplejoDeportivo.Application.Services
{
    public class ReservaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CalculadoraPrecioReserva _calculadoraPrecio;
        private readonly PublicadorEventosReserva _publicadorEventos;
        private readonly IRelojSistema _reloj;

        public ReservaService(
            IUnitOfWork unitOfWork,
            CalculadoraPrecioReserva calculadoraPrecio,
            PublicadorEventosReserva publicadorEventos,
            IRelojSistema reloj)
        {
            _unitOfWork = unitOfWork;
            _calculadoraPrecio = calculadoraPrecio;
            _publicadorEventos = publicadorEventos;
            _reloj = reloj;
        }

        public async Task<ReservaDto> CrearReserva(CrearReservaDto dto)
        {
            var ahoraUtc = _reloj.UtcNow;

            var socio = await _unitOfWork.SocioRepository.ObtenerPorId(dto.SocioId)
                ?? throw new ExcepcionEntidadNoEncontrada("Socio", dto.SocioId);

            var espacio = await _unitOfWork.EspacioRepository.ObtenerConJerarquiaYReservas(dto.EspacioId, dto.Fecha)
                ?? throw new ExcepcionEntidadNoEncontrada("Espacio", dto.EspacioId);

            var reserva = new Reserva(socio, espacio, dto.Fecha, dto.HoraInicio, dto.DuracionHoras, ahoraUtc);

            decimal montoFinal = _calculadoraPrecio.CalcularMontoFinal(reserva, socio, espacio);
            reserva.AsignarMontoTotal(montoFinal);

            await _unitOfWork.ReservaRepository.Guardar(reserva);
            await _unitOfWork.Commit();

            await _publicadorEventos.Notificar(ConstruirEvento(reserva, socio, espacio, "Creada"));

            return MapearADto(reserva, socio.Nombre, espacio.Nombre);
        }

        public async Task<ReservaDto> ConfirmarPago(int reservaId)
        {
            var ahoraUtc = _reloj.UtcNow;

            var reserva = await _unitOfWork.ReservaRepository.ObtenerPorId(reservaId)
                ?? throw new ExcepcionEntidadNoEncontrada("Reserva", reservaId);

            try
            {
                reserva.ConfirmarPago(ahoraUtc);
            }
            catch (ExcepcionDeDominio)
            {
                // Si venció al intentar confirmar, persistimos el cambio a Vencida antes de propagar el error
                await _unitOfWork.Commit();
                throw;
            }

            await _unitOfWork.Commit();
            await _publicadorEventos.Notificar(ConstruirEvento(reserva, reserva.Socio, reserva.Espacio, "Confirmada"));

            return MapearADto(reserva, reserva.Socio.Nombre, reserva.Espacio.Nombre);
        }

        public async Task<ReservaDto> CancelarReserva(int reservaId, decimal porcentajeReintegroMenos24Hs = 50m)
        {
            var ahoraUtc = _reloj.UtcNow;

            var reserva = await _unitOfWork.ReservaRepository.ObtenerPorId(reservaId)
                ?? throw new ExcepcionEntidadNoEncontrada("Reserva", reservaId);

            reserva.Cancelar(porcentajeReintegroMenos24Hs, ahoraUtc);

            await _unitOfWork.Commit();
            await _publicadorEventos.Notificar(ConstruirEvento(reserva, reserva.Socio, reserva.Espacio, "Cancelada"));

            return MapearADto(reserva, reserva.Socio.Nombre, reserva.Espacio.Nombre);
        }

        public async Task<ReservaDto> FinalizarReserva(int reservaId)
        {
            var ahoraUtc = _reloj.UtcNow;

            var reserva = await _unitOfWork.ReservaRepository.ObtenerPorId(reservaId)
                ?? throw new ExcepcionEntidadNoEncontrada("Reserva", reservaId);

            reserva.Finalizar(ahoraUtc);
            await _unitOfWork.Commit();

            return MapearADto(reserva, reserva.Socio.Nombre, reserva.Espacio.Nombre);
        }

        public async Task<ReservaDto> ObtenerPorId(int id)
        {
            var reserva = await _unitOfWork.ReservaRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Reserva", id);

            return MapearADto(reserva, reserva.Socio.Nombre, reserva.Espacio.Nombre);
        }

        public async Task<PaginadoDto<ReservaDto>> ListarPorSocioPaginado(int socioId, int pagina = 1, int tamanioPagina = 10)
        {
            var socio = await _unitOfWork.SocioRepository.ObtenerPorId(socioId)
                ?? throw new ExcepcionEntidadNoEncontrada("Socio", socioId);

            var (items, total) = await _unitOfWork.ReservaRepository.ObtenerPorSocioPaginado(socioId, pagina, tamanioPagina);

            return new PaginadoDto<ReservaDto>
            {
                Items = items.Select(r => MapearADto(r, socio.Nombre, r.Espacio?.Nombre ?? string.Empty)).ToList(),
                PaginaActual = pagina,
                TamanioPagina = tamanioPagina,
                TotalRegistros = total
            };
        }

        private static EventoReserva ConstruirEvento(Reserva r, Socio s, Espacio e, string tipoEvento) => new()
        {
            ReservaId = r.Id,
            SocioNombre = s.Nombre,
            SocioEmail = s.Email,
            EspacioNombre = e.Nombre,
            Fecha = r.Fecha,
            HoraInicio = r.HoraInicio,
            DuracionHoras = r.DuracionHoras,
            EstadoActual = r.Estado,
            MontoTotal = r.MontoTotal,
            MontoReintegrado = r.MontoReintegrado,
            TipoEvento = tipoEvento
        };

        private static ReservaDto MapearADto(Reserva r, string socioNombre, string espacioNombre) => new()
        {
            Id = r.Id,
            Fecha = r.Fecha,
            HoraInicio = r.HoraInicio,
            DuracionHoras = r.DuracionHoras,
            MontoTotal = r.MontoTotal,
            MontoReintegrado = r.MontoReintegrado,
            Estado = r.Estado,
            SocioId = r.SocioId,
            SocioNombre = socioNombre,
            EspacioId = r.EspacioId,
            EspacioNombre = espacioNombre
        };
    }
}