using AnalizadorProcesosWeb.Components;
using AnalizadorProcesosWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// --- SERVICIOS CORE ---
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<HttpStatusSupervisor>();

// Configuración optimizada de HttpClient
builder.Services.AddScoped(sp =>
{
    var supervisor = sp.GetRequiredService<HttpStatusSupervisor>();
    supervisor.InnerHandler = new HttpClientHandler();

    return new HttpClient(supervisor)
    {
        BaseAddress = new Uri("https://localhost:7077/"),
        Timeout = TimeSpan.FromSeconds(15) // Timeout corto para evitar bloqueos de RAM
    };
});

// Registro de componentes sin extras innecesarios
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// --- MIDDLEWARE PIPELINE (Solo lo esencial) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets(); // Optimización de .NET 9 para archivos CSS/JS

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();