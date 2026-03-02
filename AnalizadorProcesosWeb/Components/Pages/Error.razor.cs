using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http; // Obligatorio para reconocer HttpContext
using System.Diagnostics;

namespace AnalizadorProcesosWeb.Components.Pages
{
    public partial class Error
    {
        [CascadingParameter]
        private HttpContext? HttpContext { get; set; }

        private string? RequestId { get; set; }
        private bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        // CORRECCIÓN: 'protected override' es indispensable para Blazor
        protected override void OnInitialized()
        {
            RequestId = Activity.Current?.Id ?? HttpContext?.TraceIdentifier;
        }
    }
}