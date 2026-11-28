namespace ComplejoDeportivo.Application.Informes
{
    public class ResumenEspacioDto
    {
        public int EspacioId { get; set; }
        public string NombreEspacio { get; set; } = string.Empty;
        public int CantidadReservas { get; set; }
        public int HorasReservadas { get; set; }
        public decimal TotalRecaudado { get; set; }
    }
}