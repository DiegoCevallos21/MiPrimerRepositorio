using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampeonatoFutbol.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PartidosController : ControllerBase
{
    private readonly LigaUTNContext _context;

    public PartidosController(LigaUTNContext context)
    {
        _context = context;
    }

    // GET: api/partidos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Partido>>> GetPartidos()
    {
        // Lista simple, incluyendo los equipos para saber quién juega
        return await _context.Partidos
            .Include(p => p.EquipoLocal)
            .Include(p => p.EquipoVisitante)
            .ToListAsync();
    }

    // Funcionalidad 3: consultar un partido con TODA su información
    // GET: api/partidos/5/detalle
    [HttpGet("{id}/detalle")]
    public async Task<IActionResult> GetPartidoDetalle(int id)
    {
        // Include/ThenInclude traen los datos de las tablas relacionadas
        var partido = await _context.Partidos
            .Include(p => p.EquipoLocal)
            .Include(p => p.EquipoVisitante)
            .Include(p => p.Arbitro)
            .Include(p => p.Informe) // 1 a 1
            .Include(p => p.Convocatorias)
                .ThenInclude(c => c.Jugador) // nombre del convocado
            .Include(p => p.Goles)
                .ThenInclude(g => g.Jugador) // autor del gol
            .FirstOrDefaultAsync(p => p.Id == id);

        if (partido == null)
            return NotFound("Partido no encontrado.");

        // Objeto anónimo para que el JSON sea limpio y sin ciclos
        return Ok(new
        {
            partido.Id,
            partido.Fecha,
            partido.Cancha,

            EquipoLocal = partido.EquipoLocal.Nombre,
            EquipoVisitante = partido.EquipoVisitante.Nombre,

            // El árbitro puede ser null si aún no se asigna
            Arbitro = partido.Arbitro != null ? partido.Arbitro.Nombre : "Árbitro no asignado",

            // El informe puede ser null si el partido aún no termina
            Informe = partido.Informe == null ? null : new
            {
                partido.Informe.Observaciones,
                partido.Informe.FechaRegistro
            },

            Convocados = partido.Convocatorias.Select(c => new
            {
                c.Jugador.Nombres,
                c.Jugador.NumeroCamiseta,
                c.EsTitular
            }),

            Goles = partido.Goles.Select(g => new
            {
                g.Minuto,
                Autor = g.Jugador.Nombres
            })
        });
    }

    // Funcionalidad 4: registrar un partido cumpliendo las reglas
    // POST: api/partidos
    [HttpPost]
    public async Task<ActionResult<Partido>> PostPartido(Partido partido)
    {
        // 1. Local y visitante deben ser distintos
        if (partido.EquipoLocalId == partido.EquipoVisitanteId)
            return BadRequest("El equipo local y el visitante deben ser distintos.");

        // 2. Los equipos deben existir
        bool localExiste = await _context.Equipos.AnyAsync(e => e.Id == partido.EquipoLocalId);
        if (!localExiste) return BadRequest("El equipo local no existe.");

        bool visitanteExiste = await _context.Equipos.AnyAsync(e => e.Id == partido.EquipoVisitanteId);
        if (!visitanteExiste) return BadRequest("El equipo visitante no existe.");

        // 3. Árbitro opcional: si viene, debe existir; si no, queda en null
        if (partido.ArbitroId.HasValue && partido.ArbitroId.Value > 0)
        {
            bool arbitroExiste = await _context.Arbitros.AnyAsync(a => a.Id == partido.ArbitroId.Value);
            if (!arbitroExiste) return BadRequest("El árbitro indicado no existe.");
        }
        else
        {
            // Forzamos null para que no falle la FK (por ejemplo, si llega 0)
            partido.ArbitroId = null;
        }

        // 4. Ningún equipo puede jugar dos partidos el mismo día
        // Fecha es DateOnly (sin hora), se compara directo.
        // Se mira a cada equipo como local Y como visitante.
        bool equipoYaJuega = await _context.Partidos.AnyAsync(p =>
            p.Fecha == partido.Fecha &&
            (p.EquipoLocalId == partido.EquipoLocalId ||
             p.EquipoVisitanteId == partido.EquipoLocalId ||
             p.EquipoLocalId == partido.EquipoVisitanteId ||
             p.EquipoVisitanteId == partido.EquipoVisitanteId));

        if (equipoYaJuega)
            return BadRequest("Uno de los equipos ya tiene un partido programado para esta fecha.");

        _context.Partidos.Add(partido);
        await _context.SaveChangesAsync();

        // 201 Created apuntando al detalle del partido
        return CreatedAtAction(nameof(GetPartidoDetalle), new { id = partido.Id }, partido);
    }
}