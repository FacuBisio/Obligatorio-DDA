using ComplejoDeportivo.Domain.Entities;

namespace ComplejoDeportivo.Application.Abstracciones
{
    public interface IGeneradorTokenJwt
    {
        string GenerarToken(Usuario usuario);
    }
}