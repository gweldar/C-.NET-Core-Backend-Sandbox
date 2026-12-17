namespace EjerciciosApi.Dtos
{
    public class ControlCalidadOutputDto
    {
        public int Id { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public decimal PH { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaInspeccion { get; set; }
        public int LoteProduccionId { get; set; }
        public string CodigoLote { get; set; } = string.Empty;
    }
}