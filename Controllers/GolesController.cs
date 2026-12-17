using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampeonatoFutbol.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GolesController : ControllerBase
{
    private readonly LigaUTNContext _context;

    public GolesController(LigaUTNContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Gol>>> GetGoles()
    {
        return await _context.Goles.Include(g => g.Jugador).ToListAsync();
    }

    // Funcionalidad 5: registrar un gol
    // El minuto (1 a 120) ya lo valida [Range] del modelo
    [HttpPost]
    public async Task<ActionResult<Gol>> PostGol(Gol gol)
    {
        if (!await _context.Partidos.AnyAsync(p => p.Id == gol.PartidoId))
            return NotFound("El partido no existe.");

        if (!await _context.Jugadores.AnyAsync(j => j.Id == gol.JugadorId))
            return NotFound("El jugador no existe.");

        bool estaConvocado = await _context.Convocatorias
            .AnyAsync(c => c.PartidoId == gol.PartidoId && c.JugadorId == gol.JugadorId);
        if (!estaConvocado)
            return BadRequest("El jugador no está convocado a este partido.");

        _context.Goles.Add(gol);
        await _context.SaveChangesAsync();

        return StatusCode(201, gol);
    }
}
