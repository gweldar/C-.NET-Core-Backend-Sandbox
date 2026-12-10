namespace EjerciciosApi.Models
{
    public class EntregaMateriaPrima
    {
        public int Id {get; set;}
        public string Material {get; set;} =string.Empty;
        public decimal CantidadKg {get; set;}
        public DateTime FechaRecepcion {get; set;} = DateTime.Now;
        // falta el campo de la foreign key de la tabla de proveedores, para que apunte a un proveedor

    }
}