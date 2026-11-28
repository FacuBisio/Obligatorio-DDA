using ComplejoDeportivo.Application.Dtos;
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
    public class SociosController : ControllerBase
    {
        private readonly SocioService _socioService;

        public SociosController(SocioService socioService)
        {
            _socioService = socioService;
        }

        [HttpGet]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<PaginadoDto<SocioDto>>> Listar(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanioPagina = 10)
        {
            return Ok(await _socioService.ListarPaginado(pagina, tamanioPagina));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SocioDto>> ObtenerPorId(int id)
        {
            if (!PuedeAccederASocio(id))
                return Forbid();

            return Ok(await _socioService.ObtenerPorId(id));
        }

        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<SocioDto>> Registrar([FromBody] CrearSocioDto dto)
        {
            var creado = await _socioService.RegistrarSocio(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }

        [HttpPatch("{id:int}/categoria")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<IActionResult> CambiarCategoria(int id, [FromQuery] TipoCategoriaSocio categoria)
        {
            await _socioService.CambiarCategoria(id, categoria);
            return NoContent();
        }

        [HttpPatch("{id:int}/moroso")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<IActionResult> CambiarEstadoMoroso(int id, [FromQuery] bool esMoroso)
        {
            await _socioService.CambiarEstadoMoroso(id, esMoroso);
            return NoContent();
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