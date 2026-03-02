using AnalizadorProcesosWeb.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components; // Obligatorio para [Inject]

namespace AnalizadorProcesosWeb.Components.Pages
{
    public partial class Home
    {
        // INYECCIÓN OBLIGATORIA: Sin esta, 'Http' no existe en esta clase parcial
        [Inject] private HttpClient Http { get; set; } = default!;

        // Usamos el DTO ligero para manejar los 1,000 registros eficientemente
        private List<EvaluacionResumenDto> evaluaciones = new();
        private bool estaProcesando = false;
        private int totalRegistros = 0;
        private int registrosProcesados = 0;
        private int progreso = 0;

        // CORRECCIÓN: 'protected override' es vital para que Blazor ejecute el inicio
        protected override async Task OnInitializedAsync() => await CargarDatosDesdeApi();

        private async Task CargarDatosDesdeApi()
        {
            try
            {
                // Cache-buster para asegurar datos frescos de la API
                var t = DateTime.Now.Ticks;
                var resultado = await Http.GetFromJsonAsync<List<EvaluacionResumenDto>>($"api/Evaluaciones?t={t}");

                if (resultado != null)
                {
                    evaluaciones = resultado;
                    totalRegistros = evaluaciones.Count;
                    // Contamos los que ya tienen estado "Enviado" (2)
                    registrosProcesados = evaluaciones.Count(x => x.Estado == 2);
                    CalcularPorcentaje();
                }
            }
            catch (Exception ex)
            {
                // Agregamos una referencia clara para el log en tu laptop Dell
                Console.WriteLine($"Error de carga en la interfaz: {ex.Message}");
            }
        }

        private void CalcularPorcentaje()
        {
            if (totalRegistros > 0)
                progreso = (registrosProcesados * 100) / totalRegistros;
        }

        private async Task GuardarEnHistorial(EvaluacionResumenDto ev)
        {
            try
            {
                var historial = new RegistroProceso
                {
                    DatoAnalizar = ev.NombreProfesor,
                    ResultadoCalculo = ev.PromedioFinal ?? 0,
                    Estado = 3,
                    FechaHoraInicio = ev.FechaHoraInicio,
                    FechaHoraFin = ev.FechaHoraFin // Ahora se enviará correctamente a SQL
                };

                await Http.PostAsJsonAsync("api/Evaluaciones/guardar-historial", historial);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar historial: {ex.Message}");
            }
        }

        private async Task ProcesarTodo()
        {
            estaProcesando = true;
            var pendientes = evaluaciones.Where(e => e.Estado == 1 || e.Estado == 3).ToList();

            foreach (var ev in pendientes)
            {
                try
                {
                    ev.Estado = 3; // Estado: Procesando
                    ev.FechaHoraInicio = DateTime.Now;
                    StateHasChanged();

                    var response = await Http.PostAsync($"api/Evaluaciones/procesar/{ev.Id}", null);

                    if (response.IsSuccessStatusCode)
                    {
                        var resultado = await response.Content.ReadFromJsonAsync<RespuestaProceso>();
                        ev.PromedioFinal = resultado?.Promedio ?? 0;
                        ev.Estado = 2; // Estado: Enviado
                        ev.FechaHoraFin = DateTime.Now; // Capturamos el fin del análisis

                        await GuardarEnHistorial(ev);

                        registrosProcesados++;
                        CalcularPorcentaje();
                    }
                    else
                    {
                        ev.Estado = 1;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en registro {ev.Id}: {ex.Message}");
                    ev.Estado = 1;
                }
                finally
                {
                    StateHasChanged();
                    await Task.Delay(25); // Pausa para fluidez de la UI en la Dell
                }
            }
            estaProcesando = false;
            StateHasChanged();
        }

        private async Task ReiniciarTodo()
        {
            estaProcesando = true;
            try
            {
                var response = await Http.PostAsync("api/Evaluaciones/reiniciar", null);
                if (response.IsSuccessStatusCode) await CargarDatosDesdeApi();
            }
            catch (Exception ex) { Console.WriteLine($"Error al reiniciar: {ex.Message}"); }
            finally { estaProcesando = false; }
        }

        public class RespuestaProceso { public decimal Promedio { get; set; } }

        public class EvaluacionResumenDto
        {
            public int Id { get; set; }
            public string NombreProfesor { get; set; } = "";
            public string Carrera { get; set; } = "";
            public int Estado { get; set; }
            public decimal? PromedioFinal { get; set; }
            public DateTime? FechaHoraInicio { get; set; }
            public DateTime? FechaHoraFin { get; set; }
        }
    }
}