namespace EjerciciosApi.Dtos
{
    public class EstadisticasResumenDto
    {
        public int ProveedoresActivos { get; set; }
        public int ProveedoresInactivos { get; set; }
        public decimal KgRecibidos { get; set; }
        public int LotesAprobados { get; set; }
        public int LotesPendientes { get; set; }
        public decimal LitrosFabricados { get; set; }
        public int ControlesTotales { get; set; }
        public int ControlesAprobados { get; set; }
        public decimal PorcentajeControlesAprobados { get; set; }
        public int OrdenesMantenimientoAbiertas { get; set; }
        public int OrdenesMantenimientoCerradas { get; set; }
    }
}