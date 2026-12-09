using System.ComponentModel.DataAnnotations;

namespace EjerciciosApi.Dtos
{
    public class ProveedorDeleteDto
    {
        public string Cif { get; set; } = string.Empty;
        [Required(ErrorMessage = "El estado operativo es obligatorio.")]
        public bool? EstadoOperativo { get; set; }
    }
}