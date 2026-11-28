using ComplejoDeportivo.Application.DTOs;
using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Excepciones;
using ComplejoDeportivo.Domain.Repositories;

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

        public async Task<PaginadoDto<EspacioDto>> ListarPaginado(int pagina = 1, int tamanioPagina = 10)
        {
            var (items, total) = await _unitOfWork.EspacioRepository.ObtenerPaginado(pagina, tamanioPagina);

            return new PaginadoDto<EspacioDto>
            {
                Items = items.Select(MapearADto).ToList(),
                PaginaActual = pagina,
                TamanioPagina = tamanioPagina,
                TotalRegistros = total
            };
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