namespace ComplejoDeportivo.Application.DTOs
{
    public class CrearEspacioDto
    {
        public string Nombre { get; set; } = null!;
        public int Capacidad { get; set; }
        public decimal PrecioHoraBase { get; set; }
        public int? EspacioPadreId { get; set; }
    }

    public class EspacioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public int Capacidad { get; set; }
        public bool FueraDeServicio { get; set; }
        public decimal PrecioHoraBase { get; set; }
        public int? EspacioPadreId { get; set; }
        public bool EsDividido { get; set; }
        public List<int> SubEspaciosIds { get; set; } = new();
    }

    public record FranjaHorariaDto(
        TimeSpan HoraInicio,
        TimeSpan HoraFin,
        bool Disponible,
        string? MotivoNoDisponible
    );

    public record DisponibilidadEspacioDto(
        int EspacioId,
        string EspacioNombre,
        DateTime Fecha,
        bool FueraDeServicio,
        IReadOnlyList<FranjaHorariaDto> Franjas
    );
}