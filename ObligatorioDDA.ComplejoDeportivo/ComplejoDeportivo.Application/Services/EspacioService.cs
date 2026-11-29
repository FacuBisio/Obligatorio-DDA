using ComplejoDeportivo.Application.DTOs;
using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Excepciones;
using ComplejoDeportivo.Domain.Repositories;
using ComplejoDeportivo.Domain.Enums;

namespace ComplejoDeportivo.Application.Services
{
    public class EspacioService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EspacioService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EspacioDto> CrearEspacio(CrearEspacioDto dto)
        {
            var espacio = new Espacio(dto.Nombre, dto.Capacidad, dto.PrecioHoraBase);

            if (dto.EspacioPadreId.HasValue)
            {
                var padre = await _unitOfWork.EspacioRepository.ObtenerPorId(dto.EspacioPadreId.Value)
                    ?? throw new ExcepcionEntidadNoEncontrada("Espacio padre", dto.EspacioPadreId.Value);

                padre.AgregarSubEspacio(espacio);
            }

            await _unitOfWork.EspacioRepository.Guardar(espacio);
            await _unitOfWork.Commit();

            return MapearADto(espacio);
        }

        public async Task CambiarEstadoServicio(int id, bool fueraDeServicio)
        {
            var espacio = await _unitOfWork.EspacioRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Espacio", id);

            if (fueraDeServicio)
                espacio.PonerFueraDeServicio();
            else
                espacio.Habilitar();

            await _unitOfWork.Commit();
        }

        public async Task<EspacioDto> ObtenerPorId(int id)
        {
            var espacio = await _unitOfWork.EspacioRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Espacio", id);

            return MapearADto(espacio);
        }

        public async Task<PaginadoDto<EspacioDto>> ListarPaginado(
            int pagina,
            int tamanioPagina,
            string? nombre = null,
            bool? fueraDeServicio = null)
        {
            var (items, total) = await _unitOfWork.EspacioRepository
                .ObtenerPaginado(pagina, tamanioPagina, nombre, fueraDeServicio);

            var dtos = items.Select(MapearADto).ToList();
            return new PaginadoDto<EspacioDto>
            {
                Items = dtos,
                PaginaActual = pagina,
                TamanioPagina = tamanioPagina,
                TotalRegistros = total
            };
        }

        public async Task<DisponibilidadEspacioDto> ConsultarDisponibilidad(int espacioId, DateTime fecha)
        {
            var espacio = await _unitOfWork.EspacioRepository.ObtenerPorId(espacioId)
                ?? throw new ExcepcionEntidadNoEncontrada("Espacio", espacioId);

            var fechaSoloDia = fecha.Date;

            // Reunir IDs del espacio actual, su padre (si es subespacio) y sus hijos (si es dividido)
            var idsRelacionados = new HashSet<int> { espacio.Id };
            if (espacio.EspacioPadreId.HasValue)
                idsRelacionados.Add(espacio.EspacioPadreId.Value);
            foreach (var sub in espacio.SubEspacios)
                idsRelacionados.Add(sub.Id);

            var reservasActivas = new List<Reserva>();
            foreach (var idRel in idsRelacionados)
            {
                var reservasDelEspacio = await _unitOfWork.ReservaRepository
                    .ObtenerPorEspacioYFecha(idRel, fechaSoloDia);
                reservasActivas.AddRange(reservasDelEspacio.Where(r =>
    r.Estado == EstadoReserva.PendientePago || r.Estado == EstadoReserva.Confirmada));
            }

            var franjas = new List<FranjaHorariaDto>();

            // Horario operativo del complejo: 08:00 a 23:00 (franjas de 1 hora)
            for (int hora = 8; hora < 23; hora++)
            {
                var inicio = TimeSpan.FromHours(hora);
                var fin = TimeSpan.FromHours(hora + 1);

                if (espacio.FueraDeServicio)
                {
                    franjas.Add(new FranjaHorariaDto(inicio, fin, false, "Espacio fuera de servicio"));
                    continue;
                }

                var ocupada = reservasActivas.Any(r =>
                {
                    var reservaFin = r.HoraInicio.Add(TimeSpan.FromHours(r.DuracionHoras));
                    return inicio < reservaFin && fin > r.HoraInicio;
                });

                franjas.Add(new FranjaHorariaDto(
                    inicio,
                    fin,
                    !ocupada,
                    ocupada ? "Reservado (espacio o jerarquía asociada)" : null));
            }

            return new DisponibilidadEspacioDto(
                espacio.Id,
                espacio.Nombre,
                fechaSoloDia,
                espacio.FueraDeServicio,
                franjas);
        }

        private static EspacioDto MapearADto(Espacio e) => new()
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Capacidad = e.Capacidad,
            FueraDeServicio = e.FueraDeServicio,
            PrecioHoraBase = e.PrecioHoraBase,
            EspacioPadreId = e.EspacioPadreId,
            EsDividido = e.EsDividido(),
            SubEspaciosIds = e.SubEspacios.Select(s => s.Id).ToList()
        };
    }
}