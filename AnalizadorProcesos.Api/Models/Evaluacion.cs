using System;

namespace AnalizadorProcesos.Api.Models // Cambia el namespace para que coincida con la carpeta
{
    public class Evaluacion
    {
        public int Id { get; set; }
        public string Cedula { get; set; } = string.Empty;
        public string NombreProfesor { get; set; } = string.Empty;
        public string? CorreoProfesor { get; set; }

        // Propiedades para cálculos (P1-P10)
        public int Pregunta1 { get; set; }
        public int Pregunta2 { get; set; }
        public int Pregunta3 { get; set; }
        public int Pregunta4 { get; set; }
        public int Pregunta5 { get; set; }
        public int Pregunta6 { get; set; }
        public int Pregunta7 { get; set; }
        public int Pregunta8 { get; set; }
        public int Pregunta9 { get; set; }
        public int Pregunta10 { get; set; }

        public int CarreraId { get; set; }
        public Carrera? Carrera { get; set; }

        public int Estado { get; set; } // 1: PENDIENTE, 2: ENVIADO, 3: PROCESANDO
        public DateTime? FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
        public decimal? PromedioFinal { get; set; }
    }
}