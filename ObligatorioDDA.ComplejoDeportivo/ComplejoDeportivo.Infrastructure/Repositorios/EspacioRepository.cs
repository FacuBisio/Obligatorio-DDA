using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Repositories;
using ComplejoDeportivo.Infrastructure.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace ComplejoDeportivo.Infrastructure.Repositorios
{
    public class EspacioRepository : IEspacioRepository
    {
        private readonly AppDbContext _context;

        public EspacioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Espacio?> ObtenerPorId(int id)
        {
            return await _context.Espacios
                .Include(e => e.SubEspacios)
                .Include(e => e.EspacioPadre)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Espacio?> ObtenerConJerarquiaYReservas(int id, DateTime fecha)
        {
            var fechaSolo = fecha.Date;

            return await _context.Espacios
                .Include(e => e.Reservas.Where(r => r.Fecha == fechaSolo))
                .Include(e => e.EspacioPadre)
                    .ThenInclude(p => p!.Reservas.Where(r => r.Fecha == fechaSolo))
                .Include(e => e.SubEspacios)
                    .ThenInclude(s => s.Reservas.Where(r => r.Fecha == fechaSolo))
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<(IReadOnlyList<Espacio> Items, int Total)> ObtenerPaginado(
    int pagina,
    int tamanioPagina,
    string? nombre = null,
    bool? fueraDeServicio = null)
        {
            var query = _context.Espacios
                .Include(e => e.SubEspacios)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var termino = nombre.Trim();
                query = query.Where(e => e.Nombre.Contains(termino));
            }

            if (fueraDeServicio.HasValue)
            {
                query = query.Where(e => e.FueraDeServicio == fueraDeServicio.Value);
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.Id)
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina)
                .ToListAsync();

            return (items, total);
        }

        public async Task Guardar(Espacio espacio)
        {
            await _context.Espacios.AddAsync(espacio);
        }
    }
}