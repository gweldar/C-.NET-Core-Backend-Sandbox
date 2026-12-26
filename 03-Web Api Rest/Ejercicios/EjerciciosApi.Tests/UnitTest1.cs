using EjerciciosApi.Data;
using EjerciciosApi.Dtos;
using EjerciciosApi.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EjerciciosApi.Tests
{
    public class MantenimientoServiceTests
    {
        // Helper: crea una base de datos temporal en memoria (nueva para cada test)
        private AppDbContext CrearDbContextEnMemoria()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CrearOrdenAsync_DebeCrearOrdenConEstadoPendiente()
        {
            // 1. ARRANGE (Preparar)
            using var context = CrearDbContextEnMemoria();
            var service = new MantenimientoService(context);
            var dto = new OrdenMantenimientoInputDto
            {
                Equipo = "Bomba-01",
                Descripcion = "Fuga de presión en válvula",
                Prioridad = 1
            };

            // 2. ACT (Ejecutar)
            var resultado = await service.CrearOrdenAsync(dto);

            // 3. ASSERT (Comprobar)
            Assert.NotNull(resultado);
            Assert.Equal("Bomba-01", resultado.Equipo);
            Assert.Equal("pendiente", resultado.Estado);
            Assert.True(resultado.Id > 0);
        }

        [Fact]
        public async Task CambiarEstadoAsync_DebeGuardarEstadoEnMinusculas()
        {
            // 1. ARRANGE
            using var context = CrearDbContextEnMemoria();
            var service = new MantenimientoService(context);
            var creada = await service.CrearOrdenAsync(new OrdenMantenimientoInputDto
            {
                Equipo = "Compresor-02",
                Descripcion = "Revisión anual",
                Prioridad = 2
            });

            // 2. ACT
            var actualizada = await service.CambiarEstadoAsync(creada.Id, "COMPLETADA");

            // 3. ASSERT
            Assert.NotNull(actualizada);
            Assert.Equal("completada", actualizada.Estado);
        }
    }
}