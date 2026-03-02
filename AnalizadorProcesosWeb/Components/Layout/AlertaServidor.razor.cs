using Microsoft.AspNetCore.Components; // Obligatorio para [Inject] e IDisposable
using Microsoft.JSInterop;
using AnalizadorProcesosWeb.Services; // Obligatorio para reconocer NotificationService

namespace AnalizadorProcesosWeb.Components.Layout
{
    // Añadimos IDisposable para que el método Dispose() sea válido
    public partial class AlertaServidor : IDisposable
    {
        // INYECCIONES OBLIGATORIAS: Sin estas, el compilador no sabe qué es 'Notifier' ni 'JS'
        [Inject] private NotificationService Notifier { get; set; } = default!;
        [Inject] private IJSRuntime JS { get; set; } = default!;

        private string? tituloError;
        private string? mensajeError;
        private bool _isSubscribed;

        // CORRECCIÓN: Debe ser 'protected override' para extender el ciclo de vida de Blazor
        protected override void OnInitialized()
        {
            if (!_isSubscribed)
            {
                Notifier.OnMessageReceived -= MostrarMensaje;
                Notifier.OnMessageReceived += MostrarMensaje;
                _isSubscribed = true;
            }
        }

        private async void MostrarMensaje(string titulo, string mensaje)
        {
            tituloError = titulo;
            mensajeError = mensaje;

            await JS.InvokeVoidAsync("console.log", $"[ALERTA UI] Recibido: {titulo} - {mensaje}");

            await InvokeAsync(StateHasChanged);
        }

        private void Cerrar()
        {
            mensajeError = null;
            StateHasChanged();
        }

        public void Dispose()
        {
            if (_isSubscribed)
            {
                Notifier.OnMessageReceived -= MostrarMensaje;
                _isSubscribed = false;
            }
        }
    }
}