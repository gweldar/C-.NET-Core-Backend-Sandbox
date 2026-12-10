namespace EjerciciosApi.Dtos
{
    public class EntregaMateriaPrimaInputDto
    {
        public string Material {get; set;} =string.Empty;
        public decimal CantidadKg {get; set;}
        // falta el campo de la foreign key de la tabla de proveedores, para que apunte a un proveedor
    }
}