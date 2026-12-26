using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using EjerciciosApi.Data;
using EjerciciosApi.Models;
using EjerciciosApi.Dtos;
using EjerciciosApi.Services;
namespace EjerciciosApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MantenimientoController : ControllerBase
    {
        private readonly IMantenimientoService _mantenimientoService;
        public MantenimientoController(IMantenimientoService mantenimientoService)
        {
            _mantenimientoService = mantenimientoService;
        }
        [HttpPost]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<OrdenMantenimientoOutputDto>> CrearOrdenMantenimiento([FromBody] OrdenMantenimientoInputDto dto)
        {
            var ordenCreada = await _mantenimientoService.CrearOrdenAsync(dto);
            return Ok(ordenCreada);
        }
        [HttpGet]
        [Authorize(Roles = "Operario,Supervisor")]
        public async Task<ActionResult<PagedResultDto<OrdenMantenimientoOutputDto>>> GetOrdenesMantenimiento(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var resultado = await _mantenimientoService.GetOrdenesAsync(page, pageSize);
            return Ok(resultado);
        }
        [HttpPut("{id}/estado")]
        [Authorize(Roles = "Supervisor")]
        public async Task<ActionResult<OrdenMantenimientoOutputDto>> CambiarEstadoOrdenMantenimiento(
            int id,
            [FromBody] OrdenMantenimientoUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NuevoEstado))
                return BadRequest(new { mensaje = "El estado no puede estar vacío" });
            var ordenActualizada = await _mantenimientoService.CambiarEstadoAsync(id, dto.NuevoEstado);
            if (ordenActualizada == null)
                return NotFound(new { mensaje = $"No se encontró la orden de mantenimiento con ID {id}" });

            return Ok(ordenActualizada);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> EliminarOrdenMantenimiento(int id)
        {
            var eliminado = await _mantenimientoService.EliminarOrdenAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = $"No se encontró la orden de mantenimiento con ID {id}" });
            return Ok(new { mensaje = "Orden eliminada correctamente" });
        }
    }
}
