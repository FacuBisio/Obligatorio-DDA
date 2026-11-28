using ComplejoDeportivo.Application.Abstracciones;
using ComplejoDeportivo.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ComplejoDeportivo.Infrastructure.Servicios
{
    public class EncriptadorPassword : IEncriptadorPassword
    {
        private readonly PasswordHasher<Usuario> _hasher = new();

        public string Hashear(string passwordPlana)
        {
            return _hasher.HashPassword(null!, passwordPlana);
        }

        public bool Verificar(string passwordPlana, string passwordHash)
        {
            var resultado = _hasher.VerifyHashedPassword(null!, passwordHash, passwordPlana);
            return resultado != PasswordVerificationResult.Failed;
        }
    }
}