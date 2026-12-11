namespace EjerciciosApi.Models
{
    public class Proveedor
    {
        public int Id {get; set;}
        public string NombreEmpresa {get; set;} =string.Empty;
        public string Cif {get; set;}=string.Empty;  
        public bool EstadoOperativo {get; set;}
        public ICollection<EntregaMateriaPrima> Entregas { get; set; } = new List<EntregaMateriaPrima>();
    }
}
