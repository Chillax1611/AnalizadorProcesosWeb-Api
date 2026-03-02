using Microsoft.EntityFrameworkCore;
using AnalizadorProcesos.Api.Data; // Asegúrate que esta sea tu carpeta del contexto
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURACIÓN DEL CONTEXTO DE BASE DE DATOS (Crucial para LINQ y SP)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. CONFIGURACIÓN DE CONTROLADORES Y SERIALIZACIÓN JSON
// El AddNewtonsoftJson es vital para evitar que el monitor se vea vacío por bucles Carrera-Evaluacion
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        options.SerializerSettings.NullValueHandling = NullValueHandling.Include;
    });

// 3. CONFIGURACIÓN DE CORS (Permisos para el Monitor Blazor)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
        policy.WithOrigins("https://localhost:5239", "http://localhost:5220") // Puertos de tu Web
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. CONFIGURAR EL PIPELINE
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// EL ORDEN ES CRÍTICO: UseCors debe ir antes que MapControllers
app.UseCors("AllowBlazor");

app.UseAuthorization();

app.MapControllers();

app.Run();