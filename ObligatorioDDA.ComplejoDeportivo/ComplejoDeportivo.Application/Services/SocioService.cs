using ComplejoDeportivo.Application.Dtos;
using ComplejoDeportivo.Application.DTOs;
using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Enums;
using ComplejoDeportivo.Domain.Excepciones;
using ComplejoDeportivo.Domain.Repositories;

namespace ComplejoDeportivo.Application.Services
{
    public class SocioService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SocioService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SocioDto> RegistrarSocio(CrearSocioDto dto)
        {
            var existente = await _unitOfWork.SocioRepository.ObtenerPorEmail(dto.Email);
            if (existente is not null)
                throw new ExcepcionDeDominio($"Ya existe un socio registrado con el email '{dto.Email}'.");

            var socio = new Socio(dto.Nombre, dto.Email, dto.TipoCategoria);
            await _unitOfWork.SocioRepository.Guardar(socio);
            await _unitOfWork.Commit();

            return MapearADto(socio);
        }

        public async Task CambiarCategoria(int socioId, TipoCategoriaSocio nuevaCategoria)
        {
            var socio = await _unitOfWork.SocioRepository.ObtenerPorId(socioId)
                ?? throw new ExcepcionEntidadNoEncontrada("Socio", socioId);

            socio.CambiarCategoria(nuevaCategoria);
            await _unitOfWork.Commit();
        }

        public async Task CambiarEstadoMoroso(int socioId, bool esMoroso)
        {
            var socio = await _unitOfWork.SocioRepository.ObtenerPorId(socioId)
                ?? throw new ExcepcionEntidadNoEncontrada("Socio", socioId);

            if (esMoroso)
                socio.MarcarMoroso();
            else
                socio.LiberarMoroso();

            await _unitOfWork.Commit();
        }

        public async Task<SocioDto> ObtenerPorId(int id)
        {
            var socio = await _unitOfWork.SocioRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Socio", id);

            return MapearADto(socio);
        }

        public async Task<PaginadoDto<SocioDto>> ListarPaginado(int pagina = 1, int tamanioPagina = 10)
        {
            var (items, total) = await _unitOfWork.SocioRepository.ObtenerPaginado(pagina, tamanioPagina);

            return new PaginadoDto<SocioDto>
            {
                Items = items.Select(MapearADto).ToList(),
                PaginaActual = pagina,
                TamanioPagina = tamanioPagina,
                TotalRegistros = total
            };
        }

        private static SocioDto MapearADto(Socio s) => new()
        {
            Id = s.Id,
            Nombre = s.Nombre,
            Email = s.Email,
            EsMoroso = s.EsMoroso,
            TipoCategoria = s.TipoCategoria
        };
    }
}