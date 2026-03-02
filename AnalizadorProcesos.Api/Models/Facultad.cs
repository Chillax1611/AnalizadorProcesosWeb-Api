using System.ComponentModel.DataAnnotations;

namespace AnalizadorProcesos.Api.Models
{
    public class Facultad
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        // Relación: Una facultad tiene muchas carreras
        public ICollection<Carrera> Carreras { get; set; } = new List<Carrera>();
    }
}