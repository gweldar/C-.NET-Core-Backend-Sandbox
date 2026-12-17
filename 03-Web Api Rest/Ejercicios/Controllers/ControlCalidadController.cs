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
    public class ControlCalidadController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ControlCalidadController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<ControlCalidadOutputDto>> RegistrarControl([FromBody] ControlCalidadInputDto input)
        {
            if (string.IsNullOrWhiteSpace(input.NombreProducto))
                return BadRequest(new { mensaje = "El nombre del producto es obligatorio." });
            var lote = await _context.LotesProduccion
                .FirstOrDefaultAsync(l => l.Id == input.LoteProduccionId);
            if (lote == null)
                return NotFound(new { mensaje = $"No existe ningún lote de producción con ID {input.LoteProduccionId}." });
            string estado;
            if (input.PH >=3.8m && input.PH <=4.5m)
                estado = "CALIDAD APROBADA";
            else
                estado = "FUERA DE ESPECIFICACIÓN";
            var nuevoControl = new ControlCalidad
            {
                NombreProducto = input.NombreProducto,
                PH = input.PH,
                Estado = estado,
                FechaInspeccion = DateTime.Now,
                LoteProduccionId = input.LoteProduccionId
            };
            _context.ControlesCalidad.Add(nuevoControl);
            await _context.SaveChangesAsync();
            var outputDto = new ControlCalidadOutputDto
            {
                Id = nuevoControl.Id,
                NombreProducto = nuevoControl.NombreProducto,
                PH = nuevoControl.PH,
                Estado = nuevoControl.Estado,
                FechaInspeccion = nuevoControl.FechaInspeccion,
                LoteProduccionId = nuevoControl.LoteProduccionId,
                CodigoLote = lote.CodigoLote
            };
            return Ok(outputDto);
        }
        [HttpGet]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<IEnumerable<ControlCalidadOutputDto>>> GetControlesCalidad()
        {
            var controlesDto = await _context.ControlesCalidad
                .AsNoTracking()
                .OrderByDescending(c => c.FechaInspeccion)
                .Select(c => new ControlCalidadOutputDto
                {
                    Id = c.Id,
                    NombreProducto = c.NombreProducto,
                    PH = c.PH,
                    Estado = c.Estado,
                    FechaInspeccion = c.FechaInspeccion,
                    LoteProduccionId = c.LoteProduccionId,
                    CodigoLote = c.LoteProduccion!.CodigoLote
                })
                .ToListAsync();
            return Ok(controlesDto);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<ControlCalidadOutputDto>> GetControlPorId(int id)
        {
            var controlDto = await _context.ControlesCalidad
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new ControlCalidadOutputDto
                {
                    Id = c.Id,
                    NombreProducto = c.NombreProducto,
                    PH = c.PH,
                    Estado = c.Estado,
                    FechaInspeccion = c.FechaInspeccion,
                    LoteProduccionId = c.LoteProduccionId,
                    CodigoLote = c.LoteProduccion!.CodigoLote
                })
                .FirstOrDefaultAsync();
            if (controlDto == null)
                return NotFound(new { mensaje = $"No se encontró el control de calidad con ID {id}." });
            return Ok(controlDto);
        }
        [HttpGet("lote/{loteProduccionId}")]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<IEnumerable<ControlCalidadOutputDto>>> GetControlesPorLote(int loteProduccionId)
        {
            var existeLote = await _context.LotesProduccion
                .AnyAsync(l => l.Id == loteProduccionId);
            if (!existeLote)
                return NotFound(new { mensaje = $"No se encontró el lote de producción con ID {loteProduccionId}." });
            var controlesDto = await _context.ControlesCalidad
                .AsNoTracking()
                .Where(c => c.LoteProduccionId == loteProduccionId)
                .OrderByDescending(c => c.FechaInspeccion)
                .Select(c => new ControlCalidadOutputDto
                {
                    Id = c.Id,
                    NombreProducto = c.NombreProducto,
                    PH = c.PH,
                    Estado = c.Estado,
                    FechaInspeccion = c.FechaInspeccion,
                    LoteProduccionId = c.LoteProduccionId,
                    CodigoLote = c.LoteProduccion!.CodigoLote
                })
                .ToListAsync();
            return Ok(controlesDto);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<ControlCalidadOutputDto>> ActualizarControl(int id, [FromBody] ControlCalidadInputDto input)
        {
            var controlExistente = await _context.ControlesCalidad
                .FirstOrDefaultAsync(c => c.Id == id);
            if (controlExistente == null)
                return NotFound(new { mensaje = $"No se encontró el control de calidad con ID {id}." });
            if (string.IsNullOrWhiteSpace(input.NombreProducto))
                return BadRequest(new { mensaje = "El nombre del producto es obligatorio." });
            var lote = await _context.LotesProduccion
                .FirstOrDefaultAsync(l => l.Id == input.LoteProduccionId);
            if (lote == null)
                return NotFound(new { mensaje = $"No existe ningún lote de producción con ID {input.LoteProduccionId}." });
            string estado;
            if (input.PH >=3.8m && input.PH <=4.5m)
                estado = "CALIDAD APROBADA";
            else
                estado = "FUERA DE ESPECIFICACIÓN";
            controlExistente.NombreProducto = input.NombreProducto;
            controlExistente.PH = input.PH;
            controlExistente.Estado = estado;
            controlExistente.LoteProduccionId = input.LoteProduccionId;
            await _context.SaveChangesAsync();
            var outputDto = new ControlCalidadOutputDto
            {
                Id = controlExistente.Id,
                NombreProducto = controlExistente.NombreProducto,
                PH = controlExistente.PH,
                Estado = controlExistente.Estado,
                FechaInspeccion = controlExistente.FechaInspeccion,
                LoteProduccionId = controlExistente.LoteProduccionId,
                CodigoLote = lote.CodigoLote
            };
            return Ok(outputDto);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> EliminarControl(int id)
        {
            var controlExistente = await _context.ControlesCalidad.FindAsync(id);
            if (controlExistente == null)
                return NotFound(new { mensaje = $"No se encontró el control de calidad con ID {id} para eliminar." });
            _context.ControlesCalidad.Remove(controlExistente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
