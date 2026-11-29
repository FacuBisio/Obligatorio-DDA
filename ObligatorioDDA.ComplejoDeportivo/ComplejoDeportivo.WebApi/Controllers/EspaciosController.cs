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
    public class EspaciosController : ControllerBase
    {
        private readonly EspacioService _espacioService;

        public EspaciosController(EspacioService espacioService)
        {
            _espacioService = espacioService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginadoDto<EspacioDto>>> Listar(
    [FromQuery] int pagina = 1,
    [FromQuery] int tamanioPagina = 10,
    [FromQuery] string? nombre = null,
    [FromQuery] bool? fueraDeServicio = null)
        {
            return Ok(await _espacioService.ListarPaginado(pagina, tamanioPagina, nombre, fueraDeServicio));
        }

        [HttpGet("{id:int}/disponibilidad")]
        public async Task<ActionResult<DisponibilidadEspacioDto>> ConsultarDisponibilidad(
            int id,
            [FromQuery] DateTime fecha)
        {
            return Ok(await _espacioService.ConsultarDisponibilidad(id, fecha));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EspacioDto>> ObtenerPorId(int id)
        {
            return Ok(await _espacioService.ObtenerPorId(id));
        }

        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<EspacioDto>> Crear([FromBody] CrearEspacioDto dto)
        {
            var creado = await _espacioService.CrearEspacio(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }

        [HttpPatch("{id:int}/estado-servicio")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<IActionResult> CambiarEstadoServicio(int id, [FromQuery] bool fueraDeServicio)
        {
            await _espacioService.CambiarEstadoServicio(id, fueraDeServicio);
            return NoContent();
        }
    }
}