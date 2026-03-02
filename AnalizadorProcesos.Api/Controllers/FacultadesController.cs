using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AnalizadorProcesos.Api.Data;

namespace AnalizadorProcesos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacultadesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FacultadesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                // REQUISITO: LINQ ordenado para una mejor experiencia de usuario
                var facultades = await _context.Facultades
                    .OrderBy(f => f.Nombre)
                    .Select(f => new { f.Id, f.Nombre }) // Proyección segura
                    .ToListAsync();

                return Ok(facultades);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}