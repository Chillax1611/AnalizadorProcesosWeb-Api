namespace AnalizadorProcesosWeb.Services
{
    public class NotificationService
    {
        public event Action<string, string>? OnMessageReceived;

        // Cambiamos ShowError por Notify para que Busqueda.razor funcione
        public void Notify(string titulo, string mensaje)
        {
            OnMessageReceived?.Invoke(titulo, mensaje);
        }

        // Mantenemos ShowError como alias por si lo usas en otro lado
        public void ShowError(string titulo, string mensaje) => Notify(titulo, mensaje);
    }
}