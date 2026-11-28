using ComplejoDeportivo.Domain.Enums;

namespace ComplejoDeportivo.Application.Dtos
{
    public class CrearSocioDto
    {
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public TipoCategoriaSocio TipoCategoria { get; set; } = TipoCategoriaSocio.Regular;
    }

    public class SocioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool EsMoroso { get; set; }
        public TipoCategoriaSocio TipoCategoria { get; set; }
    }
}