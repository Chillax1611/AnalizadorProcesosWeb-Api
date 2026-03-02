using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Net.Http.Json;
using AnalizadorProcesosWeb.Models;
using AnalizadorProcesosWeb.Services; // Obligatorio para reconocer el NotificationService

namespace AnalizadorProcesosWeb.Components.Pages
{
    public partial class Busqueda
    {
        // INYECCIONES OBLIGATORIAS: Sin estas, 'Http' y 'Notifier' causan el error CS0103
        [Inject] private HttpClient Http { get; set; } = default!;
        [Inject] private NotificationService Notifier { get; set; } = default!;

        private string criterioSeleccionado = "Nombre";
        private string terminoBusqueda = "";

        private List<EvaluacionResumenDto> listaResultados = new();
        private Evaluacion? docenteEncontrado = null;

        private bool estaBuscando = false;
        private bool mostrandoFlash = false;

        private async Task RealizarBusqueda()
        {
            docenteEncontrado = null;
            listaResultados.Clear();
            estaBuscando = true;

            try
            {
                string url = "api/Evaluaciones";
                if (!string.IsNullOrWhiteSpace(terminoBusqueda))
                {
                    url += criterioSeleccionado == "Nombre"
                        ? $"?nombre={Uri.EscapeDataString(terminoBusqueda)}"
                        : $"?carrera={Uri.EscapeDataString(terminoBusqueda)}";
                }

                var resultado = await Http.GetFromJsonAsync<List<EvaluacionResumenDto>>(url);

                if (resultado == null || !resultado.Any())
                {
                    // Notifier ahora es reconocido gracias a la inyección
                    Notifier.Notify("Búsqueda sin resultados", $"No se encontró ningún registro para '{terminoBusqueda}' en la UNACH.");
                }
                else
                {
                    listaResultados = resultado;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de búsqueda en la Dell: {ex.Message}");
                Notifier.Notify("Error de Conexión", "No se pudo establecer contacto con el servidor de la UNACH.");
            }
            finally { estaBuscando = false; }
        }

        private async Task ProcesarCarreraMasivo()
        {
            estaBuscando = true;
            var pendientes = listaResultados.Where(e => e.Estado != 2).ToList();

            foreach (var ev in pendientes)
            {
                ev.Estado = 3;
                StateHasChanged();

                await Http.PostAsync($"api/Evaluaciones/procesar/{ev.Id}", null);

                ev.Estado = 2;
                ev.FechaHoraFin = DateTime.Now;
            }

            await RealizarBusqueda();
            estaBuscando = false;
        }

        private async Task VerDetalleFicha(int id)
        {
            try
            {
                docenteEncontrado = await Http.GetFromJsonAsync<Evaluacion>($"api/Evaluaciones/buscar-ficha?termino={id}");
            }
            catch
            {
                Notifier.Notify("Error de Carga", "No se pudo recuperar la ficha técnica del docente.");
            }
        }

        private async Task ReanalizarIndividual()
        {
            if (docenteEncontrado == null) return;
            estaBuscando = true;

            var docenteEnLista = listaResultados.FirstOrDefault(d => d.Id == docenteEncontrado.Id);
            if (docenteEnLista != null)
            {
                docenteEnLista.Estado = 3;
                StateHasChanged();
            }

            try
            {
                await Http.PostAsync($"api/Evaluaciones/procesar/{docenteEncontrado.Id}", null);
                await VerDetalleFicha(docenteEncontrado.Id);

                if (docenteEnLista != null && docenteEncontrado != null)
                {
                    docenteEnLista.Estado = docenteEncontrado.Estado;
                    docenteEnLista.PromedioFinal = docenteEncontrado.PromedioFinal;
                    docenteEnLista.FechaHoraFin = docenteEncontrado.FechaHoraFin;
                }

                mostrandoFlash = true;
                StateHasChanged();

                await Task.Delay(1200);
                mostrandoFlash = false;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally
            {
                estaBuscando = false;
                StateHasChanged();
            }
        }

        private async Task HandleKeyUp(KeyboardEventArgs e)
        {
            if (e.Key == "Enter" && !string.IsNullOrWhiteSpace(terminoBusqueda))
                await RealizarBusqueda();
        }

        public class EvaluacionResumenDto
        {
            public int Id { get; set; }
            public string NombreProfesor { get; set; } = "";
            public string Carrera { get; set; } = "";
            public int Estado { get; set; }
            public decimal? PromedioFinal { get; set; }
            public DateTime? FechaHoraFin { get; set; }
        }
    }
}