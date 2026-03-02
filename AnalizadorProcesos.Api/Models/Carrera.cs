using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnalizadorProcesos.Api.Models
{
    public class Carrera
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        // VITAL PARA EL DASHBOARD: Relación con Facultad
        [Required]
        public int FacultadId { get; set; }

        [ForeignKey("FacultadId")]
        public Facultad? Facultad { get; set; }
    }
}