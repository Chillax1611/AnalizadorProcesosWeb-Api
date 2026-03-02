namespace AnalizadorProcesosWeb.Models
{
    public class RegistroProceso
    {
        public string? DatoAnalizar { get; set; }
        public decimal ResultadoCalculo { get; set; }
        public int Estado { get; set; }
        public DateTime? FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
    }
}