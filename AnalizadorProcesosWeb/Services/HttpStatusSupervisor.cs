using System.Net;
using System.Net.Http;
using AnalizadorProcesosWeb.Services;

namespace AnalizadorProcesosWeb.Services
{
    public class HttpStatusSupervisor : DelegatingHandler
    {
        private readonly NotificationService _notifier;

        public HttpStatusSupervisor(NotificationService notifier)
        {
            _notifier = notifier;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                // Intentamos la comunicación normal con la API
                var response = await base.SendAsync(request, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    string mensaje = response.StatusCode switch
                    {
                        HttpStatusCode.NotFound => "El recurso solicitado no existe (404).",
                        HttpStatusCode.InternalServerError => "Error crítico en el servidor (500).",
                        HttpStatusCode.Unauthorized => "Acceso no autorizado (401).",
                        _ => $"Error inesperado: {response.ReasonPhrase}"
                    };
                    _notifier.ShowError("Error de API", mensaje);
                }
                return response;
            }
            // CAPTURA DEFINITIVA: Atrapamos la cancelación que Visual Studio reportaba
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException || ex is OperationCanceledException)
            {
                // Log para la consola de Visual Studio
                Console.WriteLine($"[SUPERVISOR] Error de conexión detectado: {ex.Message}");

                // Activamos la notificación visual para el usuario
                _notifier.ShowError("Servidor Offline", "No se pudo establecer conexión. Verifique que la API de la UNACH esté iniciada.");

                // Re-lanzamos la excepción para detener el proceso en la página (ej. Monitor o Búsqueda)
                throw;
            }
        }
    }
}