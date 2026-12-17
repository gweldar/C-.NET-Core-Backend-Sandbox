namespace EjerciciosApi.Dtos
{
    public class ControlCalidadInputDto
    {
        public string NombreProducto { get; set; } = string.Empty;
        public decimal PH { get; set; }
        public int LoteProduccionId { get; set; }
    }
}