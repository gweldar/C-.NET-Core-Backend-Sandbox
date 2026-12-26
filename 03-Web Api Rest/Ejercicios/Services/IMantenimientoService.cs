using EjerciciosApi.Dtos;
namespace EjerciciosApi.Services
{
    public interface IMantenimientoService
    {
        Task<PagedResultDto<OrdenMantenimientoOutputDto>> GetOrdenesAsync(int page, int pageSize);
        Task<OrdenMantenimientoOutputDto> CrearOrdenAsync(OrdenMantenimientoInputDto dto);
        Task<OrdenMantenimientoOutputDto?> CambiarEstadoAsync(int id, string nuevoEstado);
        Task<bool> EliminarOrdenAsync(int id);
    }
}