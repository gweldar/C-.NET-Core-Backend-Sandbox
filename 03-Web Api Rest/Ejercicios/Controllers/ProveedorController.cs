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
    public class ProveedorController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProveedorController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<ProveedorOutputDto>> InputProveedor(ProveedorInputDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NombreEmpresa))
                return BadRequest("El nombre de la empresa no puede estar vacío");
            if (string.IsNullOrWhiteSpace(dto.Cif))
                return BadRequest("El CIF no puede estar vacío");
            if (await _context .Proveedores.AnyAsync(p=> p.Cif ==dto.Cif))
                return BadRequest("El CIF ya está registrado");
            var nuevoProveedor = new Proveedor
            {
                NombreEmpresa = dto.NombreEmpresa,
                Cif = dto.Cif,
                EstadoOperativo =true,
            };
            _context.Proveedores.Add(nuevoProveedor);
            await _context.SaveChangesAsync();
            var outputDto = new ProveedorOutputDto
            {
                Id = nuevoProveedor.Id,
                NombreEmpresa = nuevoProveedor.NombreEmpresa,
                Cif = nuevoProveedor.Cif,
                EstadoOperativo = nuevoProveedor.EstadoOperativo,
            };
            return Ok(outputDto);
        }
        [HttpGet]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<IEnumerable<ProveedorOutputDto>>> GetProveedores()
        {
            var proveedoresDto = await _context.Proveedores
                .AsNoTracking()
                .Where(p => p.EstadoOperativo)
                .Select(proveedor => new ProveedorOutputDto
                {
                    Id = proveedor.Id,
                    NombreEmpresa = proveedor.NombreEmpresa,
                    Cif = proveedor.Cif,
                    EstadoOperativo = proveedor.EstadoOperativo,
                    TotalEntregas = proveedor.Entregas.Count()
                })
                .ToListAsync();
            return Ok(proveedoresDto);
        }
        [HttpPut("{id}/estado")]
        [Authorize(Roles = "Supervisor")]
        public async Task<ActionResult<ProveedorOutputDto>> CambiarEstadoProveedor(int id, [FromBody] ProveedorDeleteDto dto)
        {
            var proveedor = await _context.Proveedores
                .FirstOrDefaultAsync(p => p.Id == id);
            if (proveedor == null)
                return NotFound(new { mensaje = $"No se encontró el proveedor con ID {id}" });
            if (string.IsNullOrWhiteSpace(dto.Cif))
                return BadRequest(new { mensaje = "El CIF no puede estar vacío" });
            proveedor.EstadoOperativo = dto.EstadoOperativo!.Value;
            await _context.SaveChangesAsync();
            int TotalEntregas = await _context.Entregas.CountAsync(e => e.ProveedorId == proveedor.Id);
            var OutputDto = new ProveedorOutputDto
            {
                Id = proveedor.Id,
                NombreEmpresa = proveedor.NombreEmpresa,
                Cif = proveedor.Cif,
                EstadoOperativo = proveedor.EstadoOperativo,
                TotalEntregas = TotalEntregas
            };
            return Ok(OutputDto);
        }
    }
}
