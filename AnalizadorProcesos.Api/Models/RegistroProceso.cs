using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnalizadorProcesos.Api.Models
{
    [Table("RegistrosProceso")] // Mapeo exacto a tu tabla
    public class RegistroProceso
    {
        [Key]
        public int Id { get; set; }

        public string? DatoAnalizar { get; set; } // Nombre del docente o ID

        public decimal? ResultadoCalculo { get; set; } // Promedio final

        public int? Estado { get; set; } // 3: Finalizado

        public DateTime? FechaRegistro { get; set; } = DateTime.Now;

        public DateTime? FechaHoraInicio { get; set; }

        public DateTime? FechaHoraFin { get; set; }
    }
}