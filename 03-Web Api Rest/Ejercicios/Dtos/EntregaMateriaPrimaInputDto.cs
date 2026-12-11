namespace EjerciciosApi.Dtos
{
    public class EntregaMateriaPrimaInputDto
    {
        public string Material {get; set;} =string.Empty;
        public decimal CantidadKg {get; set;}
        public int ProveedorId { get; set; }
    }
}
