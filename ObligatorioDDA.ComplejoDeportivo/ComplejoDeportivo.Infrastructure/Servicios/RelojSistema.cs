using ComplejoDeportivo.Application.Abstracciones;

namespace ComplejoDeportivo.Infrastructure.Servicios
{
    public class RelojSistema : IRelojSistema
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}