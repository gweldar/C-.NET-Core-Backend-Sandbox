using EjerciciosApi.Data;
using EjerciciosApi.Dtos;
using EjerciciosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EjerciciosApi.Services
{
    public class MantenimientoService : IMantenimientoService
    {
        private readonly AppDbContext _context;

        public MantenimientoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<OrdenMantenimientoOutputDto>> GetOrdenesAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var query = _context.OrdenesMantenimiento.AsNoTracking();
            int totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(o => o.FechaCreacion)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OrdenMantenimientoOutputDto
                {
                    Id = o.Id,
                    Equipo = o.Equipo,
                    Descripcion = o.Descripcion,
                    Prioridad = o.Prioridad,
                    Estado = o.Estado,
                    FechaCreacion = o.FechaCreacion
                })
                .ToListAsync();

            return new PagedResultDto<OrdenMantenimientoOutputDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                Items = items
            };
        }

        public async Task<OrdenMantenimientoOutputDto> CrearOrdenAsync(OrdenMantenimientoInputDto dto)
        {
            var nuevaOrden = new OrdenMantenimiento
            {
                Equipo = dto.Equipo,
                Descripcion = dto.Descripcion,
                Prioridad = dto.Prioridad,
                Estado = "pendiente",
                FechaCreacion = DateTime.UtcNow
            };

            _context.OrdenesMantenimiento.Add(nuevaOrden);
            await _context.SaveChangesAsync();

            return new OrdenMantenimientoOutputDto
            {
                Id = nuevaOrden.Id,
                Equipo = nuevaOrden.Equipo,
                Descripcion = nuevaOrden.Descripcion,
                Prioridad = nuevaOrden.Prioridad,
                Estado = nuevaOrden.Estado,
                FechaCreacion = nuevaOrden.FechaCreacion
            };
        }

        public async Task<OrdenMantenimientoOutputDto?> CambiarEstadoAsync(int id, string nuevoEstado)
        {
            var orden = await _context.OrdenesMantenimiento
                .FirstOrDefaultAsync(m => m.Id == id);

            if (orden == null)
                return null;

            orden.Estado = nuevoEstado.ToLower();
            await _context.SaveChangesAsync();

            return new OrdenMantenimientoOutputDto
            {
                Id = orden.Id,
                Equipo = orden.Equipo,
                Descripcion = orden.Descripcion,
                Prioridad = orden.Prioridad,
                Estado = orden.Estado,
                FechaCreacion = orden.FechaCreacion
            };
        }

        public async Task<bool> EliminarOrdenAsync(int id)
        {
            var orden = await _context.OrdenesMantenimiento
                .FirstOrDefaultAsync(m => m.Id == id);

            if (orden == null)
                return false;

            _context.OrdenesMantenimiento.Remove(orden);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}