using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Net.Http.Json;           // Obligatorio para usar GetFromJsonAsync
using AnalizadorProcesosWeb.Models;    // Obligatorio para reconocer las clases Facultad y Carrera

namespace AnalizadorProcesosWeb.Components.Pages
{
    public partial class Dashboard
    {
        // INYECCIONES OBLIGATORIAS: Sin estas, 'Http' y 'JS' no existen en el contexto
        [Inject] private HttpClient Http { get; set; } = default!;
        [Inject] private IJSRuntime JS { get; set; } = default!;

        private DateTime ultimaSincronizacion = DateTime.Now;
        private List<Facultad> facultades = new();
        private List<Carrera> todasLasCarreras = new();
        private List<Carrera> carrerasFiltradas = new();
        private List<EvaluacionResumenDto> evaluacionesFiltradas = new();
        private List<ChartData> rankingTop = new();

        private int selectedFacultadId = 0;
        private int selectedCarreraId = 0;
        private bool estaCargando = true;
        private double promedioFinal = 0;

        // CORRECCIÓN: 'protected override' es necesario para que Blazor reconozca el evento
        protected override async Task OnInitializedAsync() => await CargarDatosIniciales();

        private async Task CargarDatosIniciales()
        {
            estaCargando = true;
            try
            {
                facultades = await Http.GetFromJsonAsync<List<Facultad>>("api/Facultades") ?? new();
                todasLasCarreras = await Http.GetFromJsonAsync<List<Carrera>>("api/Carreras") ?? new();
                await ActualizarVista();
            }
            catch (Exception ex) { Console.WriteLine($"Error de carga: {ex.Message}"); }
            finally { estaCargando = false; }
        }

        private async Task OnFacultadChanged(ChangeEventArgs e)
        {
            selectedFacultadId = int.Parse(e.Value?.ToString() ?? "0");
            selectedCarreraId = 0;
            carrerasFiltradas = todasLasCarreras.Where(c => c.FacultadId == selectedFacultadId).ToList();
            StateHasChanged();
        }

        private async Task ActualizarVista()
        {
            estaCargando = true;
            ultimaSincronizacion = DateTime.Now;

            try
            {
                var url = $"api/Evaluaciones?facultadId={selectedFacultadId}&carreraId={selectedCarreraId}";
                evaluacionesFiltradas = await Http.GetFromJsonAsync<List<EvaluacionResumenDto>>(url) ?? new();

                CalcularMetricas();

                estaCargando = false;
                StateHasChanged();

                await Task.Delay(150);
                await RenderizarGrafico();
            }
            catch (Exception ex) { Console.WriteLine($"Error al filtrar: {ex.Message}"); }
            finally { estaCargando = false; }
        }

        private void CalcularMetricas()
        {
            var procesados = evaluacionesFiltradas.Where(x => x.Estado == 2 && x.PromedioFinal > 0).ToList();
            promedioFinal = procesados.Any() ? (double)procesados.Average(x => x.PromedioFinal ?? 0) : 0;

            rankingTop = procesados
                .GroupBy(x => x.Carrera)
                .Select(g => new ChartData
                {
                    Label = g.Key,
                    Value = (double)g.Average(x => x.PromedioFinal ?? 0)
                })
                .OrderByDescending(x => x.Value)
                .Take(5)
                .ToList();
        }

        private int CalcularParticipacion()
        {
            if (!evaluacionesFiltradas.Any()) return 0;
            return (evaluacionesFiltradas.Count(x => x.Estado == 2) * 100) / evaluacionesFiltradas.Count;
        }

        private async Task RenderizarGrafico()
        {
            var datosGrafico = evaluacionesFiltradas
                .Where(x => x.Estado == 2)
                .GroupBy(x => x.Carrera)
                .Select(g => new { Nombre = g.Key, Promedio = (double)g.Average(x => x.PromedioFinal ?? 0) })
                .OrderByDescending(x => x.Promedio)
                .ToList();

            if (datosGrafico.Any())
            {
                var labels = datosGrafico.Select(d => d.Nombre).ToArray();
                var values = datosGrafico.Select(d => d.Promedio).ToArray();

                await JS.InvokeVoidAsync("setupChart",
                    "graficoFacultades",
                    labels,
                    values,
                    "Promedio de Heteroevaluación por Carrera");
            }
        }

        private async Task ExportarReporte()
        {
            if (estaCargando || !evaluacionesFiltradas.Any()) return;

            var csvHeader = "ID,Nombre del Profesor,Carrera,Estado,Promedio Final\n";

            var csvData = evaluacionesFiltradas.Select(ev =>
                $"{ev.Id}," +
                $"\"{ev.NombreProfessor}\"," +
                $"\"{ev.Carrera}\"," +
                $"{(ev.Estado == 2 ? "ENVIADO" : ev.Estado == 3 ? "PROCESANDO" : "PENDIENTE")}," +
                $"{(ev.PromedioFinal?.ToString("F2") ?? "0.00")}"
            );

            var finalCsv = csvHeader + string.Join("\n", csvData);
            var fileName = $"Reporte_UNACH_{DateTime.Now:yyyyMMdd_HHmm}.csv";

            await JS.InvokeVoidAsync("downloadFile", fileName, finalCsv);
        }

        // Estas clases pueden quedarse aquí o moverse a archivos separados en la carpeta Models
        public class EvaluacionResumenDto
        {
            public int Id { get; set; }
            public string NombreProfessor { get; set; } = "";
            public string Carrera { get; set; } = "";
            public int Estado { get; set; }
            public decimal? PromedioFinal { get; set; }
        }

        public class ChartData
        {
            public string Label { get; set; } = "";
            public double Value { get; set; }
        }
    }
}