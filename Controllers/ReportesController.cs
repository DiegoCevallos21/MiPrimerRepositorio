using WebApplication1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampeonatoFutbol.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportesController : ControllerBase
{
    private readonly LigaUTNContext _context;

    public ReportesController(LigaUTNContext context)
    {
        _context = context;
    }

    // Funcionalidad 6: tabla de goleadores, de mayor a menor
    // GET: api/reportes/goleadores
    [HttpGet("goleadores")]
    public async Task<IActionResult> GetTablaGoleadores()
    {
        var tabla = await _context.Jugadores
            .Where(j => j.Goles.Any())   // solo jugadores con al menos un gol
            .Select(j => new
            {
                j.Id,
                j.Nombres,
                Equipo = j.Equipo.Nombre,
                TotalGoles = j.Goles.Count()   // cantidad de goles del jugador
            })
            .OrderByDescending(x => x.TotalGoles)   // de mayor a menor
            .ToListAsync();

        // Si no hay goles, devuelve lista vacía
        return Ok(tabla);
    }
}
