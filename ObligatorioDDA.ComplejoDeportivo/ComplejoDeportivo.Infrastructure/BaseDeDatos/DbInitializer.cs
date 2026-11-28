using ComplejoDeportivo.Application.Abstracciones;
using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ComplejoDeportivo.Infrastructure.BaseDeDatos
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context, IEncriptadorPassword encriptador)
        {
            await context.Database.MigrateAsync();

            if (!await context.Espacios.AnyAsync())
            {
                // Espacio compuesto (Cancha F11 dividida en dos canchas F5)
                var cancha11 = new Espacio("Cancha Fútbol 11 Principal", 22, 2400m);
                var cancha5Norte = new Espacio("Cancha Fútbol 5 Norte", 10, 1400m);
                var cancha5Sur = new Espacio("Cancha Fútbol 5 Sur", 10, 1400m);

                cancha11.AgregarSubEspacio(cancha5Norte);
                cancha11.AgregarSubEspacio(cancha5Sur);

                var canchaTenis = new Espacio("Cancha Tenis Polvo de Ladrillo", 4, 900m);
                var canchaPadel = new Espacio("Cancha Pádel Cristal", 4, 1100m);

                await context.Espacios.AddRangeAsync(cancha11, canchaTenis, canchaPadel);
                await context.SaveChangesAsync();
            }

            if (!await context.Socios.AnyAsync())
            {
                var socioRegular = new Socio("Juan Pérez", "juan.perez@club.com", TipoCategoriaSocio.Regular);
                var socioPremium = new Socio("María Gómez", "maria.gomez@club.com", TipoCategoriaSocio.Premium);

                await context.Socios.AddRangeAsync(socioRegular, socioPremium);
                await context.SaveChangesAsync();

                if (!await context.Usuarios.AnyAsync())
                {
                    var admin = new Usuario(
                        "admin@complejo.com",
                        encriptador.Hashear("Admin123!"),
                        RolUsuario.Administrador);

                    var usuarioSocio = new Usuario(
                        "maria.gomez@club.com",
                        encriptador.Hashear("Socio123!"),
                        RolUsuario.Socio,
                        socioPremium.Id);

                    await context.Usuarios.AddRangeAsync(admin, usuarioSocio);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}