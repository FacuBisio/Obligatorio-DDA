using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Excepciones;

namespace ComplejoDeportivo.Tests.Dominio
{
    public class EspacioTests
    {
        private static readonly DateTime AhoraUtc = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
        private static readonly DateTime Manana = new(2026, 12, 11, 0, 0, 0);

        [Theory]
        [InlineData("", 10, 1000)]
        [InlineData("   ", 10, 1000)]
        [InlineData("Cancha 1", 0, 1000)]
        [InlineData("Cancha 1", -5, 1000)]
        [InlineData("Cancha 1", 10, 0)]
        [InlineData("Cancha 1", 10, -100)]
        public void CrearEspacio_ConDatosInvalidos_LanzaExcepcionDeDominio(string nombre, int capacidad, decimal precio)
        {
            Assert.Throws<ExcepcionDeDominio>(() => new Espacio(nombre, capacidad, precio));
        }

        [Fact]
        public void CalcularTarifaBase_MultiplicaPrecioPorDuracion()
        {
            var espacio = new Espacio("Cancha Fútbol 5", 10, 1500m);

            var tarifa = espacio.CalcularTarifaBase(2);

            Assert.Equal(3000m, tarifa);
        }

        [Fact]
        public void AgregarSubEspacio_NoPermiteCiclosNiDuplicadosNiAutoContencion()
        {
            var cancha11 = new Espacio("Cancha Fútbol 11", 22, 4000m);
            var cancha7A = new Espacio("Cancha Fútbol 7 A", 14, 2200m);
            var cancha5 = new Espacio("Cancha Fútbol 5", 10, 1500m);

            cancha11.AgregarSubEspacio(cancha7A);
            cancha7A.AgregarSubEspacio(cancha5);

            Assert.True(cancha11.EsDividido());
            Assert.Throws<ExcepcionDeDominio>(() => cancha11.AgregarSubEspacio(cancha11));
            Assert.Throws<ExcepcionDeDominio>(() => cancha11.AgregarSubEspacio(cancha7A));
            Assert.Throws<ExcepcionDeDominio>(() => cancha5.AgregarSubEspacio(cancha11));
        }

        [Fact]
        public void EstaDisponible_SiPadreEstaFueraDeServicio_SubEspacioTampocoDisponible()
        {
            var cancha11 = new Espacio("Cancha Fútbol 11", 22, 4000m);
            var cancha7A = new Espacio("Cancha Fútbol 7 A", 14, 2200m);
            cancha11.AgregarSubEspacio(cancha7A);

            cancha11.PonerFueraDeServicio();

            Assert.False(cancha11.EstaDisponible(Manana, new TimeSpan(18, 0, 0), 1, AhoraUtc));
            Assert.False(cancha7A.EstaDisponible(Manana, new TimeSpan(18, 0, 0), 1, AhoraUtc));

            cancha11.Habilitar();
            Assert.True(cancha7A.EstaDisponible(Manana, new TimeSpan(18, 0, 0), 1, AhoraUtc));
        }

        [Fact]
        public void EstaDisponible_ReservaEnPadreBloqueaSubEspacios_YReservaEnSubEspacioBloqueaPadrePeroNoHermano()
        {
            var cancha11 = new Espacio("Cancha Fútbol 11", 22, 4000m);
            var cancha7A = new Espacio("Cancha Fútbol 7 A", 14, 2200m);
            var cancha7B = new Espacio("Cancha Fútbol 7 B", 14, 2200m);
            cancha11.AgregarSubEspacio(cancha7A);
            cancha11.AgregarSubEspacio(cancha7B);

            var socio = new Socio("Juan Pérez", "juan@test.com");
            var franja = new TimeSpan(19, 0, 0);

            // Se reserva el sub-espacio A: bloquea al padre (11), pero deja libre al hermano (7 B)
            var reserva7A = new Reserva(socio, cancha7A, Manana, franja, 1, AhoraUtc);
            // Simulamos que el repositorio cargó la colección de reservas del sub-espacio
            var campoReservas = typeof(Espacio).GetField("_reservas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
            ((List<Reserva>)campoReservas.GetValue(cancha7A)!).Add(reserva7A);

            Assert.False(cancha7A.EstaDisponible(Manana, franja, 1, AhoraUtc));
            Assert.False(cancha11.EstaDisponible(Manana, franja, 1, AhoraUtc));
            Assert.True(cancha7B.EstaDisponible(Manana, franja, 1, AhoraUtc));
        }
    }
}