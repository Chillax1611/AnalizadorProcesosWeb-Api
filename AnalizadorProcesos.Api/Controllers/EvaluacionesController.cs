using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using AnalizadorProcesos.Api.Data;
using AnalizadorProcesos.Api.Models;
using AnalizadorProcesos.Api.DTOs;
using System.Data;

namespace AnalizadorProcesos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public partial class EvaluacionesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EvaluacionesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? nombre, [FromQuery] string? carrera, [FromQuery] int? facultadId, [FromQuery] int? carreraId)
        {
            try
            {
                var query = _context.Evaluaciones
                    .Include(e => e.Carrera)
                    .ThenInclude(c => c!.Facultad) // '!' para asegurar que Carrera no es nula al incluir Facultad
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(nombre))
                    query = query.Where(e => e.NombreProfesor.Contains(nombre));
                else if (!string.IsNullOrWhiteSpace(carrera))
                    // CORRECCIÓN: Usamos '!' directamente en la propiedad para satisfacer al compilador
                    query = query.Where(e => e.Carrera != null && e.Carrera!.Nombre.Contains(carrera));

                if (facultadId.HasValue && facultadId > 0)
                    query = query.Where(e => e.Carrera != null && e.Carrera!.FacultadId == facultadId);

                if (carreraId.HasValue && carreraId > 0)
                    query = query.Where(e => e.CarreraId == carreraId);

                var lista = await query
                    .OrderBy(e => e.Id)
                    .Select(e => new EvaluacionResumenDto
                    {
                        Id = e.Id,
                        NombreProfesor = e.NombreProfesor,
                        // Acceso seguro para evitar advertencias en el mapeo
                        Carrera = e.Carrera != null ? e.Carrera.Nombre : "Sin Carrera",
                        Estado = e.Estado,
                        PromedioFinal = e.PromedioFinal,
                        FechaHoraFin = e.FechaHoraFin,
                        FechaHoraInicio = e.FechaHoraInicio
                    })
                    .ToListAsync();

                return Ok(lista);
            }
            catch (Exception ex) { return BadRequest($"Error: {ex.Message}"); }
        }

        [HttpGet("buscar-ficha")]
        public async Task<IActionResult> BuscarFicha([FromQuery] string termino)
        {
            if (string.IsNullOrEmpty(termino)) return BadRequest("Término vacío.");

            var docente = await _context.Evaluaciones
                .Include(e => e.Carrera)
                .ThenInclude(c => c!.Facultad)
                .FirstOrDefaultAsync(e => e.Cedula == termino ||
                                          e.NombreProfesor.Contains(termino) ||
                                          e.Id.ToString() == termino);

            if (docente == null) return NotFound("No se encontró el docente.");
            return Ok(docente);
        }

        [HttpPost("procesar/{id}")]
        public async Task<IActionResult> Procesar(int id)
        {
            var evaluacion = await _context.Evaluaciones.FindAsync(id);
            if (evaluacion == null) return NotFound();

            try
            {
                if (evaluacion.Estado != 3)
                {
                    evaluacion.Estado = 3;
                    evaluacion.FechaHoraInicio = DateTime.Now;
                    await _context.SaveChangesAsync();
                }

                await _context.Database.ExecuteSqlRawAsync("EXEC sp_ProcesarEvaluacion @IdEvaluacion",
                    new SqlParameter("@IdEvaluacion", id));

                // Recargamos el objeto de la base de datos
                await _context.Entry(evaluacion).ReloadAsync();

                evaluacion.Estado = 2;
                evaluacion.FechaHoraFin = DateTime.Now;

                await _context.SaveChangesAsync();

                
                return Ok(new { promedio = evaluacion!.PromedioFinal ?? 0 });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("guardar-historial")]
        public async Task<IActionResult> GuardarHistorial([FromBody] RegistroProceso nuevoRegistro)
        {
            if (nuevoRegistro == null) return BadRequest("Datos inválidos.");

            try
            {
                if (nuevoRegistro.FechaRegistro == null)
                    nuevoRegistro.FechaRegistro = DateTime.Now;

                _context.RegistrosProceso.Add(nuevoRegistro);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Historial guardado." });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("historial-resumen")]
        public async Task<IActionResult> GetHistorialResumen()
        {
            try
            {
                var resumen = await _context.RegistrosProceso
                    .GroupBy(r => r.DatoAnalizar)
                    .Select(grupo => grupo
                        .OrderByDescending(r => r!.FechaRegistro) // '!' añadido para seguridad de ordenamiento
                        .First())
                    .ToListAsync();

                return Ok(resumen);
            }
            catch (Exception ex) { return BadRequest($"Error al obtener resumen: {ex.Message}"); }
        }

        [HttpPost("reanalizar-filtrados")]
        public async Task<IActionResult> ReanalizarFiltrados([FromQuery] string? nombre, [FromQuery] string? carrera, [FromQuery] int? facultadId, [FromQuery] int? carreraId)
        {
            try
            {
                var query = _context.Evaluaciones.AsQueryable();

                if (!string.IsNullOrWhiteSpace(nombre))
                    query = query.Where(e => e.NombreProfesor.Contains(nombre));
                else if (!string.IsNullOrWhiteSpace(carrera))
                    query = query.Where(e => e.Carrera != null && e.Carrera!.Nombre.Contains(carrera));

                if (facultadId.HasValue && facultadId > 0)
                    query = query.Where(e => e.Carrera != null && e.Carrera!.FacultadId == facultadId);

                if (carreraId.HasValue && carreraId > 0)
                    query = query.Where(e => e.CarreraId == carreraId);

                var ids = await query.Select(e => e.Id).ToListAsync();

                foreach (var id in ids)
                {
                    await _context.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE Evaluaciones SET Estado = 1, PromedioFinal = 0 WHERE Id = {id}");
                }

                return Ok(new { mensaje = $"{ids.Count} registros preparados." });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("reiniciar")]
        public async Task<IActionResult> Reiniciar()
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE Evaluaciones SET Estado = 1, PromedioFinal = 0, FechaHoraFin = NULL, FechaHoraInicio = NULL");
                return Ok(new { mensaje = "Monitor reiniciado." });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}