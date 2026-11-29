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
                // 1. Espacio compuesto / divisible (Composite)
                var cancha11 = new Espacio("Cancha Fútbol 11 Principal", 22, 2400m);
                var cancha5Norte = new Espacio("Cancha Fútbol 5 Norte", 10, 1400m);
                var cancha5Sur = new Espacio("Cancha Fútbol 5 Sur", 10, 1400m);

                cancha11.AgregarSubEspacio(cancha5Norte);
                cancha11.AgregarSubEspacio(cancha5Sur);

                // 2. Espacios simples activos
                var canchaTenis = new Espacio("Cancha Tenis Polvo de Ladrillo", 4, 900m);
                var canchaPadel = new Espacio("Cancha Pádel Cristal", 4, 1100m);

                // 3. Espacio fuera de servicio (Requerimiento 10)
                var canchaBasket = new Espacio("Cancha Básquetbol Techada", 10, 1500m);
                canchaBasket.PonerFueraDeServicio();

                await context.Espacios.AddRangeAsync(cancha11, canchaTenis, canchaPadel, canchaBasket);
                await context.SaveChangesAsync();
            }

            if (!await context.Socios.AnyAsync())
            {
                var socioRegular = new Socio("Juan Pérez", "juan.perez@club.com", TipoCategoriaSocio.Regular);
                var socioPremium = new Socio("María Gómez", "maria.gomez@club.com", TipoCategoriaSocio.Premium);

                // Socio moroso (Requerimiento 10)
                var socioMoroso = new Socio("Carlos Rodríguez", "carlos.rodriguez@club.com", TipoCategoriaSocio.Regular);
                socioMoroso.MarcarMoroso();

                await context.Socios.AddRangeAsync(socioRegular, socioPremium, socioMoroso);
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

                // Reservas en distintos estados (Requerimiento 10)
                if (!await context.Reservas.AnyAsync())
                {
                    var canchaTenis = await context.Espacios
                        .Include(e => e.SubEspacios)
                        .FirstAsync(e => e.Nombre.Contains("Tenis"));
                    var canchaPadel = await context.Espacios
                        .Include(e => e.SubEspacios)
                        .FirstAsync(e => e.Nombre.Contains("Pádel"));
                    var cancha5Sur = await context.Espacios
                        .Include(e => e.SubEspacios)
                        .FirstAsync(e => e.Nombre.Contains("Sur"));

                    var ahoraUtc = DateTime.UtcNow;

                    // 1. PendientePago (futura)
                    var resPendiente = new Reserva(
                        socioRegular,
                        canchaTenis,
                        ahoraUtc.Date.AddDays(2),
                        new TimeSpan(18, 0, 0),
                        1,
                        ahoraUtc);
                    resPendiente.AsignarMontoTotal(1080m);

                    // 2. Confirmada (futura)
                    var resConfirmada = new Reserva(
                        socioPremium,
                        canchaPadel,
                        ahoraUtc.Date.AddDays(3),
                        new TimeSpan(20, 0, 0),
                        2,
                        ahoraUtc);
                    resConfirmada.AsignarMontoTotal(2112m);
                    resConfirmada.ConfirmarPago(ahoraUtc);

                    // 3. Cancelada (futura con más de 24h de anticipación)
                    var resCancelada = new Reserva(
                        socioRegular,
                        cancha5Sur,
                        ahoraUtc.Date.AddDays(4),
                        new TimeSpan(17, 0, 0),
                        1,
                        ahoraUtc);
                    resCancelada.AsignarMontoTotal(1400m);
                    resCancelada.ConfirmarPago(ahoraUtc);
                    resCancelada.Cancelar(50m, ahoraUtc);

                    // 4. Finalizada (pasada: creada hace 3 días para jugar hace 2 días)
                    var resFinalizada = new Reserva(
                        socioPremium,
                        canchaTenis,
                        ahoraUtc.Date.AddDays(-2),
                        new TimeSpan(19, 0, 0),
                        1,
                        ahoraUtc.AddDays(-3));
                    resFinalizada.AsignarMontoTotal(918m);
                    resFinalizada.ConfirmarPago(ahoraUtc.AddDays(-3));
                    resFinalizada.Finalizar(ahoraUtc);

                    await context.Reservas.AddRangeAsync(resPendiente, resConfirmada, resCancelada, resFinalizada);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}