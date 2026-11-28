using ComplejoDeportivo.Application.Informes;
using ComplejoDeportivo.Domain.Enums;
using ComplejoDeportivo.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComplejoDeportivo.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = nameof(RolUsuario.Administrador))]
    public class InformesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public InformesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("ocupacion")]
        public async Task<IActionResult> ObtenerInformeOcupacion(
            [FromQuery] DateTime desde,
            [FromQuery] DateTime hasta,
            [FromQuery] string formato = "tabla")
        {
            GeneradorInformeOcupacion generador = formato.Trim().ToLowerInvariant() switch
            {
                "csv" => new InformeOcupacionCsv(_unitOfWork),
                _ => new InformeOcupacionTabla(_unitOfWork)
            };

            var contenido = await generador.GenerarInforme(desde, hasta);
            return Ok(new { formato = formato.ToLowerInvariant(), reporte = contenido });
        }
    }
}