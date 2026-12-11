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
    public class EntregaMateriaPrimaController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EntregaMateriaPrimaController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<EntregaMateriaPrimaOutputDto>> RegistrarEntrega(EntregaMateriaPrimaInputDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Material))
                return BadRequest("El nombre de la materia prima no puede estar vacío");
            if (dto.CantidadKg <= 0)
                return BadRequest("La cantidad de kg no puede ser cero o negativa");
            var proveedor = await _context.Proveedores
                .FirstOrDefaultAsync(p => p.Id == dto.ProveedorId);
            if (proveedor == null)
                return NotFound($"No existe ningún proveedor con ID {dto.ProveedorId}");
            if (!proveedor.EstadoOperativo)
                return BadRequest("No se pueden registrar entregas de un proveedor inactivo");
            var nuevaEntrega = new EntregaMateriaPrima
            {
                Material = dto.Material,
                CantidadKg = dto.CantidadKg,
                FechaRecepcion = DateTime.Now,
                ProveedorId = dto.ProveedorId
            };
            _context.Entregas.Add(nuevaEntrega);
            await _context.SaveChangesAsync();
            var outputDto = new EntregaMateriaPrimaOutputDto
            {
                Id = nuevaEntrega.Id,
                Material = nuevaEntrega.Material,
                CantidadKg = nuevaEntrega.CantidadKg,
                FechaRecepcion = nuevaEntrega.FechaRecepcion,
                ProveedorId = nuevaEntrega.ProveedorId,
                NombreProveedor = proveedor.NombreEmpresa
            };
            return Ok(outputDto);
        }
        [HttpGet]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<IEnumerable<EntregaMateriaPrimaOutputDto>>> GetEntregas()
        {
            var entregasDto = await _context.Entregas
                .AsNoTracking()
                .OrderByDescending(entrega => entrega.FechaRecepcion)
                .Select(entrega => new EntregaMateriaPrimaOutputDto
                {
                    Id = entrega.Id,
                    Material = entrega.Material,
                    CantidadKg = entrega.CantidadKg,
                    FechaRecepcion = entrega.FechaRecepcion,
                    ProveedorId = entrega.ProveedorId,
                    NombreProveedor = entrega.Proveedor!.NombreEmpresa   
                })
                .ToListAsync();
            return Ok(entregasDto);
        }
        [HttpGet("proveedor/{proveedorId}")]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<IEnumerable<EntregaMateriaPrimaOutputDto>>> GetEntregasPorProveedor(int proveedorId)
        {
            var proveedor = await _context.Proveedores
                .AnyAsync(p => p.Id == proveedorId);
            if (!proveedor)
                return NotFound($"No se encontró el proveedor con ID {proveedorId}" );
           var entregasDto = await _context.Entregas
            .AsNoTracking()
            .Where(entregas => entregas.ProveedorId == proveedorId)
            .OrderByDescending(entregas => entregas.FechaRecepcion)
            .Select(entrega => new EntregaMateriaPrimaOutputDto
            {
                Id = entrega.Id,
                Material = entrega.Material,
                CantidadKg = entrega.CantidadKg,
                FechaRecepcion = entrega.FechaRecepcion,
                ProveedorId = entrega.ProveedorId,
                NombreProveedor = entrega.Proveedor!.NombreEmpresa
            })
            .ToListAsync();

            return Ok(entregasDto);
        }
    }
}
