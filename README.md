¡Aquí tienes el contenido listo para copiar y pegar! Lo he ajustado para que refleje exactamente tu nueva estructura de Monorepo (API + Web) y resalte el nivel profesional de tu trabajo para la UNACH.

Para agregarlo, solo haz clic en el botón verde "Add a README" que aparece en tu GitHub y pega lo siguiente:

Analizador de Procesos Web & API - UNACH
Descripción del Proyecto
Esta solución integral de Inteligencia Académica fue desarrollada para la Universidad Nacional de Chimborazo (UNACH) con el objetivo de optimizar el procesamiento masivo de heteroevaluaciones docentes. El sistema permite analizar y monitorear más de 1,000 registros en tiempo real, garantizando la integridad de los datos mediante una arquitectura desacoplada.

Estructura del Monorepo
El proyecto está organizado en una arquitectura de repositorio único para facilitar la sincronización entre el cliente y el servidor:

/AnalizadorProcesos.Api: Backend robusto desarrollado en .NET 9 que gestiona la lógica de negocio y la persistencia en SQL Server.

/AnalizadorProcesosWeb: Frontend moderno en Blazor Web App que consume los servicios de la API mediante Inyección de Dependencias.

Características Principales
Dashboard Interactivo: Visualización de estadísticas de rendimiento académico utilizando Chart.js.

Monitor de Procesos: Seguimiento en tiempo real del estado de procesamiento (Pendiente, Procesando, Finalizado).

Gestión de Datos: Buscador avanzado por docente y facultad con integración de filtros complejos.

Arquitectura Profesional: Implementación de Code-Behind y Dependency Injection para un código limpio y mantenible.

Tecnologías Utilizadas
Lenguaje: C# / .NET 9.

Frontend: Blazor (Interactive Server Mode).

Backend: ASP.NET Core Web API.

Base de Datos: SQL Server / Entity Framework Core.

Control de Versiones: Git & GitHub.

Instrucción de Configuración
Clonación: git clone https://github.com/Chillax1611/AnalizadorProcesosWeb-Api.git.

Base de Datos: Configurar la cadena de conexión en el appsettings.json de la API.

Ejecución: En Visual Studio, establecer "Proyectos de inicio múltiples" para arrancar la API y la Web simultáneamente.

Desarrollador
Leonardo Valentin Ordoñez Delgado - Estudiante de Ingeniería de Software.
