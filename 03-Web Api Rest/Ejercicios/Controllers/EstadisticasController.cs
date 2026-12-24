using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using EjerciciosApi.Data;
using EjerciciosApi.Dtos;
namespace EjerciciosApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EstadisticasController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EstadisticasController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("resumen")]
        [Authorize(Roles = "Supervisor")]
        public async Task<ActionResult<EstadisticasResumenDto>> GetEstadisticasResumen()
        {
            // Proveedores
            int proveedoresActivos = await _context.Proveedores
                .AsNoTracking()
                .CountAsync(p => p.EstadoOperativo);
            int proveedoresInactivos = await _context.Proveedores
                .AsNoTracking()
                .CountAsync(p => !p.EstadoOperativo);
            // Materia Prima
            var cantidadesKg = await _context.Entregas
                .AsNoTracking()
                .Select(e => e.CantidadKg)
                .ToListAsync();
            decimal kgRecibidos = cantidadesKg.Sum();

            // Producción
            int lotesAprobados = await _context.LotesProduccion
                .AsNoTracking()
                .CountAsync(l => l.Aprobado);
            int lotesPendientes = await _context.LotesProduccion
                .AsNoTracking()
                .CountAsync(l => !l.Aprobado);
            var cantidadesLitros = await _context.LotesProduccion
                .AsNoTracking()
                .Select(l => l.CantidadLitros)
                .ToListAsync();
            decimal litrosFabricados = cantidadesLitros.Sum();
            // Controles de Calidad
            int controlesTotales = await _context.ControlesCalidad
                .AsNoTracking()
                .CountAsync();
            int controlesAprobados = await _context.ControlesCalidad
                .AsNoTracking()
                .CountAsync(c => c.Estado == "CALIDAD APROBADA");
            decimal porcentajeAprobados = controlesTotales > 0
                ? Math.Round((decimal)controlesAprobados / controlesTotales * 100, 2)
                : 0;
            // Mantenimiento
            int ordenesAbiertas = await _context.OrdenesMantenimiento
                .AsNoTracking()
                .CountAsync(o => o.Estado != "cerrada"); // es un controlador muy antiguo deberia estar en booleano para mayor seguridad
            int ordenesCerradas = await _context.OrdenesMantenimiento
                .AsNoTracking()
                .CountAsync(o => o.Estado == "cerrada");
            // Crear el DTO de resumen
            var resumen = new EstadisticasResumenDto
            {
                ProveedoresActivos = proveedoresActivos,
                ProveedoresInactivos = proveedoresInactivos,
                KgRecibidos = kgRecibidos,
                LotesAprobados = lotesAprobados,
                LotesPendientes = lotesPendientes,
                LitrosFabricados = litrosFabricados,
                ControlesTotales = controlesTotales,
                ControlesAprobados = controlesAprobados,
                PorcentajeControlesAprobados = porcentajeAprobados,
                OrdenesMantenimientoAbiertas = ordenesAbiertas,
                OrdenesMantenimientoCerradas = ordenesCerradas
            };

            return Ok(resumen);
        }
    }
}