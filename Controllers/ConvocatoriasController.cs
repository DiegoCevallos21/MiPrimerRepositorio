using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampeonatoFutbol.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ConvocatoriasController : ControllerBase
{
    private readonly LigaUTNContext _context;

    public ConvocatoriasController(LigaUTNContext context)
    {
        _context = context;
    }

    // POST: api/convocatorias
    [HttpPost]
    public async Task<ActionResult<Convocatoria>> PostConvocatoria(Convocatoria convocatoria)
    {
        // 1. Validar que el partido exista
        var partido = await _context.Partidos.FindAsync(convocatoria.PartidoId);
        if (partido == null) return NotFound("El partido no existe.");

        // 2. Validar que el jugador exista
        var jugador = await _context.Jugadores.FindAsync(convocatoria.JugadorId);
        if (jugador == null) return NotFound("El jugador no existe.");

        // 3. REGLA LÓGICA: El jugador debe pertenecer al equipo local o visitante
        if (jugador.EquipoId != partido.EquipoLocalId && jugador.EquipoId != partido.EquipoVisitanteId)
            return BadRequest("El jugador no pertenece a ninguno de los dos equipos de este partido.");

        // 4. Regla de la rúbrica: Un jugador no puede ser convocado dos veces
        bool yaConvocado = await _context.Convocatorias
            .AnyAsync(c => c.PartidoId == convocatoria.PartidoId && c.JugadorId == convocatoria.JugadorId);

        if (yaConvocado)
            return BadRequest("El jugador ya está convocado a este partido.");

        _context.Convocatorias.Add(convocatoria);
        await _context.SaveChangesAsync();

        return Ok(convocatoria);
    }
}
