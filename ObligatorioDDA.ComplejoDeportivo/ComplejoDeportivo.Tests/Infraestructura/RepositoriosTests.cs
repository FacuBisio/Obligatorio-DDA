using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Enums;
using ComplejoDeportivo.Infrastructure;
using ComplejoDeportivo.Infrastructure.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace ComplejoDeportivo.Tests.Infraestructura
{
    public class RepositoriosTests
    {
        private static AppDbContext CrearContextoEnMemoria()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task EspacioRepository_ObtenerConJerarquiaYReservas_CargaSubEspaciosYReservasDeLaFecha()
        {
            using var context = CrearContextoEnMemoria();
            using var uow = new UnitOfWork(context);

            var cancha11 = new Espacio("Cancha Fútbol 11", 22, 4000m);
            var cancha7A = new Espacio("Cancha Fútbol 7 A", 14, 2200m);
            var cancha7B = new Espacio("Cancha Fútbol 7 B", 14, 2200m);
            cancha11.AgregarSubEspacio(cancha7A);
            cancha11.AgregarSubEspacio(cancha7B);

            var socio = new Socio("Nicolás De La Cruz", "nico@test.com");

            await uow.EspacioRepository.Guardar(cancha11);
            await uow.SocioRepository.Guardar(socio);
            await uow.Commit();

            var ahoraUtc = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
            var fechaReserva = new DateTime(2026, 12, 11);
            var reserva = new Reserva(socio, cancha7A, fechaReserva, new TimeSpan(19, 0, 0), 1, ahoraUtc);
            reserva.AsignarMontoTotal(2200m);

            await uow.ReservaRepository.Guardar(reserva);
            await uow.Commit();

            // Limpiamos el change tracker para forzar lectura real desde la base en memoria
            context.ChangeTracker.Clear();

            var recuperado = await uow.EspacioRepository.ObtenerConJerarquiaYReservas(cancha11.Id, fechaReserva);

            Assert.NotNull(recuperado);
            Assert.Equal(2, recuperado!.SubEspacios.Count);
            var subA = recuperado.SubEspacios.First(s => s.Nombre == "Cancha Fútbol 7 A");
            Assert.Single(subA.Reservas);
        }

        [Fact]
        public async Task ReservaRepository_ObtenerPorSocioPaginado_RespetaPaginacionYTotal()
        {
            using var context = CrearContextoEnMemoria();
            using var uow = new UnitOfWork(context);

            var socio = new Socio("Rodrigo Bentancur", "rodrigo@test.com", TipoCategoriaSocio.Premium);
            var espacio = new Espacio("Cancha Pádel 1", 4, 1200m);
            await uow.SocioRepository.Guardar(socio);
            await uow.EspacioRepository.Guardar(espacio);
            await uow.Commit();

            var ahoraUtc = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
            for (int i = 0; i < 5; i++)
            {
                var r = new Reserva(socio, espacio, new DateTime(2026, 12, 11 + i), new TimeSpan(18, 0, 0), 1, ahoraUtc);
                r.AsignarMontoTotal(1200m);
                await uow.ReservaRepository.Guardar(r);
            }
            await uow.Commit();

            var (items, total) = await uow.ReservaRepository.ObtenerPorSocioPaginado(socio.Id, pagina: 2, tamanioPagina: 2);

            Assert.Equal(5, total);
            Assert.Equal(2, items.Count);
        }
    }
}