namespace AnalizadorProcesos.Api.DTOs
{
    public class EvaluacionResumenDto
    {
        public int Id { get; set; }
        public string NombreProfesor { get; set; } = string.Empty;
        public string Carrera { get; set; } = string.Empty;
        public int Estado { get; set; }
        public decimal? PromedioFinal { get; set; }

        // --- PROPIEDADES VITALES PARA LA HORA ---
        public DateTime? FechaHoraFin { get; set; }
        public DateTime? FechaHoraInicio { get; set; }
    }
}