namespace EjerciciosApi.Dtos
{
    public class ProveedorOutputDto
    {
        public int Id { get; set; }
        public string NombreEmpresa { get; set; } = string.Empty;
        public string Cif { get; set; } = string.Empty;
        public bool EstadoOperativo {get; set;}
        public int TotalEntregas {get; set;}
    }
}