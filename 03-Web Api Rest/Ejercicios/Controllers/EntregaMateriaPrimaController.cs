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
        public async Task<ActionResult<EntregaMateriaPrimaOutputDto>> InputProveedor(EntregaMateriaPrimaInputDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Material))
                return BadRequest("El nombre de la materia prima no puede estar vacío");
            if (dto.CantidadKg <= 0)
                return BadRequest("La cantidad de kg no puede ser cero o negativa");
            var nuevaEntrega = new EntregaMateriaPrima
            {
                Material = dto.Material,
                CantidadKg = dto.CantidadKg,
                FechaRecepcion = DateTime.Now
            };
            _context.Entregas.Add(nuevaEntrega);
            await _context.SaveChangesAsync();
            var outputDto = new EntregaMateriaPrimaOutputDto
            {
                Id = nuevaEntrega.Id,
                Material = nuevaEntrega.Material,
                CantidadKg = nuevaEntrega.CantidadKg,
                FechaRecepcion = nuevaEntrega.FechaRecepcion
            };
            return Ok(outputDto);
        }
        [HttpGet]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<IEnumerable<EntregaMateriaPrimaOutputDto>>> GetEntregas()
        {
            var entregasDto = await _context.Entregas
                .AsNoTracking()
                .Select(entrega => new EntregaMateriaPrimaOutputDto
                {
                    Id = entrega.Id,
                    Material = entrega.Material,
                    CantidadKg = entrega.CantidadKg,
                    FechaRecepcion = entrega.FechaRecepcion
                    // falta el campo de la foreign key de la tabla de proveedores, para ver todas   
                })
                .OrderByDescending(entrega => entrega.FechaRecepcion)
                .ToListAsync();
            return Ok(entregasDto);
        }
    }
}