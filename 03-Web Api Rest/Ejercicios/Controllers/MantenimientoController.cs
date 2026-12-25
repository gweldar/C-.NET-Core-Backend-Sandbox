using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using EjerciciosApi.Data;
using EjerciciosApi.Models;
using EjerciciosApi.Dtos;
namespace EjerciciosApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MantenimientoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MantenimientoController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<OrdenMantenimientoOutputDto>> CrearOrdenMantenimiento(OrdenMantenimientoInputDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Equipo))
                return BadRequest("El equipo no puede estar vacio");
            if (string.IsNullOrWhiteSpace(dto.Descripcion))
                return BadRequest("La descripcion no puede estar vacia");
            if (dto.Prioridad <0 || dto.Prioridad > 3)
                return BadRequest("La prioridad debe ser un valor entre 0 y 3");
            var nuevoOrdenMantenimiento = new OrdenMantenimiento
            {
                Equipo = dto.Equipo,
                Descripcion = dto.Descripcion,
                Prioridad = dto.Prioridad,
                Estado ="Pendiente",
                FechaCreacion = DateTime.Now
            };
            _context.OrdenesMantenimiento.Add(nuevoOrdenMantenimiento);
            await _context.SaveChangesAsync();
            var outputDto = new OrdenMantenimientoOutputDto
            {
                Id = nuevoOrdenMantenimiento.Id,
                Equipo = nuevoOrdenMantenimiento.Equipo,
                Descripcion = nuevoOrdenMantenimiento.Descripcion,
                Prioridad = nuevoOrdenMantenimiento.Prioridad,
                Estado = nuevoOrdenMantenimiento.Estado,
                FechaCreacion = nuevoOrdenMantenimiento.FechaCreacion
            };
            return Ok(outputDto);
        }
        [HttpGet]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<PagedResultDto<OrdenMantenimientoOutputDto>>> GetOrdenesMantenimiento(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;
            var query = _context.OrdenesMantenimiento.AsNoTracking();
            int totalItems = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.FechaCreacion) // Importante ordenar siempre al paginar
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
            var resultado = new PagedResultDto<OrdenMantenimientoOutputDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                Items = items
            };
            return Ok(resultado);
        }
        [Authorize(Roles = "Supervisor")]
        [HttpPut("{id}/estado")]
        public async Task<ActionResult<OrdenMantenimientoOutputDto>> CambiarEstadoOrdenMantenimiento(int id, [FromBody] OrdenMantenimientoUpdateDto dto)
        {
            var estadoMantenimiento = await _context.OrdenesMantenimiento
                .FirstOrDefaultAsync(mantenimiento => mantenimiento.Id == id);
            if (estadoMantenimiento == null)
                return NotFound(new { mensaje = $"No se encontró la orden de mantenimiento con ID {id}" });
            if (string.IsNullOrWhiteSpace(dto.NuevoEstado))
                return BadRequest(new { mensaje = "El estado no puede estar vacío" });
            
            estadoMantenimiento.Estado = dto.NuevoEstado.ToLower();
            await _context.SaveChangesAsync();
            var OutputDto = new OrdenMantenimientoOutputDto
            {
                Id = estadoMantenimiento.Id,
                Equipo = estadoMantenimiento.Equipo,
                Descripcion = estadoMantenimiento.Descripcion,
                Prioridad = estadoMantenimiento.Prioridad,
                Estado = estadoMantenimiento.Estado,
                FechaCreacion = estadoMantenimiento.FechaCreacion
            };
            return Ok(OutputDto);
        }
        [Authorize(Roles = "Supervisor")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarOrdenMantenimiento(int id)
        {
            var OrdenMantenimiento = await _context.OrdenesMantenimiento
                .FirstOrDefaultAsync(mantenimiento => mantenimiento.Id == id);
            if (OrdenMantenimiento == null)
                return NotFound(new { Mensaje = $"No se encontró la orden de mantenimiento con ID {id} para eliminar." });
             _context.OrdenesMantenimiento.Remove(OrdenMantenimiento);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
