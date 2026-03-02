using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AnalizadorProcesos.Api.Data;

namespace AnalizadorProcesos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarrerasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CarrerasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                // Traemos la relación con FacultadId para que el Dashboard pueda filtrar en el cliente
                var carreras = await _context.Carreras
                    .OrderBy(c => c.Nombre)
                    .Select(c => new { c.Id, c.Nombre, c.FacultadId })
                    .ToListAsync();

                return Ok(carreras);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}