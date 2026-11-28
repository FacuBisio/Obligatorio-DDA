using ComplejoDeportivo.Application.DTOs;
using ComplejoDeportivo.Application.Services;
using ComplejoDeportivo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComplejoDeportivo.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReservasController : ControllerBase
    {
        private readonly ReservaService _reservaService;

        public ReservasController(ReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReservaDto>> ObtenerPorId(int id)
        {
            var reserva = await _reservaService.ObtenerPorId(id);

            if (!PuedeAccederASocio(reserva.SocioId))
                return Forbid();

            return Ok(reserva);
        }

        [HttpGet("socio/{socioId:int}")]
        public async Task<ActionResult<PaginadoDto<ReservaDto>>> ListarPorSocio(
            int socioId,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanioPagina = 10)
        {
            if (!PuedeAccederASocio(socioId))
                return Forbid();

            return Ok(await _reservaService.ListarPorSocioPaginado(socioId, pagina, tamanioPagina));
        }

        [HttpPost]
        public async Task<ActionResult<ReservaDto>> Crear([FromBody] CrearReservaDto dto)
        {
            if (!PuedeAccederASocio(dto.SocioId))
                return Forbid();

            var creada = await _reservaService.CrearReserva(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
        }

        [HttpPatch("{id:int}/confirmar-pago")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<ReservaDto>> ConfirmarPago(int id)
        {
            return Ok(await _reservaService.ConfirmarPago(id));
        }

        [HttpPatch("{id:int}/cancelar")]
        public async Task<ActionResult<ReservaDto>> Cancelar(int id, [FromBody] CancelarReservaDto? dto = null)
        {
            var reserva = await _reservaService.ObtenerPorId(id);

            if (!PuedeAccederASocio(reserva.SocioId))
                return Forbid();

            var porcentaje = dto?.PorcentajeReintegroMenos24Hs ?? 50m;
            return Ok(await _reservaService.CancelarReserva(id, porcentaje));
        }

        [HttpPatch("{id:int}/finalizar")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<ReservaDto>> Finalizar(int id)
        {
            return Ok(await _reservaService.FinalizarReserva(id));
        }

        private bool PuedeAccederASocio(int socioIdObjetivo)
        {
            if (User.IsInRole(nameof(RolUsuario.Administrador)))
                return true;

            var claimSocioId = User.FindFirst("socioId")?.Value;
            return int.TryParse(claimSocioId, out int socioIdToken) && socioIdToken == socioIdObjetivo;
        }
    }
}