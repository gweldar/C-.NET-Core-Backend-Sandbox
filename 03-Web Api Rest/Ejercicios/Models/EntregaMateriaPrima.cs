namespace EjerciciosApi.Models
{
    public class EntregaMateriaPrima
    {
        public int Id {get; set;}
        public string Material {get; set;} =string.Empty;
        public decimal CantidadKg {get; set;}
        public DateTime FechaRecepcion {get; set;} = DateTime.Now;
        public int ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }

    }
}
