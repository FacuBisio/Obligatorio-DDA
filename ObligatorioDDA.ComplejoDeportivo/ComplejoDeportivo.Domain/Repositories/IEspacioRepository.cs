using ComplejoDeportivo.Domain.Entities;

namespace ComplejoDeportivo.Domain.Repositories
{
    public interface IEspacioRepository
    {
        Task<Espacio?> ObtenerPorId(int id);
        Task<Espacio?> ObtenerConJerarquiaYReservas(int id, DateTime fecha);
        Task<(IReadOnlyList<Espacio> Items, int Total)> ObtenerPaginado(
    int pagina,
    int tamanioPagina,
    string? nombre = null,
    bool? fueraDeServicio = null);
        Task Guardar(Espacio espacio);
    }
}