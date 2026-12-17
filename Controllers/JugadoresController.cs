using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampeonatoFutbol.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class JugadoresController : ControllerBase
{
    private readonly LigaUTNContext _context;

    public JugadoresController(LigaUTNContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Jugador>>> GetJugadores()
    {
        return await _context.Jugadores.Include(j => j.Equipo).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Jugador>> GetJugador(int id)
    {
        var jugador = await _context.Jugadores.Include(j => j.Equipo)
            .FirstOrDefaultAsync(j => j.Id == id);
        if (jugador == null) return NotFound("Jugador no encontrado.");
        return Ok(jugador);
    }

    // Funcionalidad 2: buscar por cédula
    [HttpGet("cedula/{cedula}")]
    public async Task<ActionResult<Jugador>> GetJugadorPorCedula(string cedula)
    {
        var jugador = await _context.Jugadores.Include(j => j.Equipo)
            .FirstOrDefaultAsync(j => j.Cedula == cedula);
        if (jugador == null) return NotFound("No existe un jugador con esa cédula.");
        return Ok(jugador);
    }

    [HttpPost]
    public async Task<ActionResult<Jugador>> PostJugador(Jugador jugador)
    {
        // Las tres reglas viven en un solo método
        var error = await Validar(jugador);
        if (error != null) return BadRequest(error);

        _context.Jugadores.Add(jugador);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetJugador), new { id = jugador.Id }, jugador);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutJugador(int id, Jugador jugador)
    {
        if (id != jugador.Id) return BadRequest("El Id de la ruta no coincide con el del cuerpo.");

        var existente = await _context.Jugadores.FindAsync(id);
        if (existente == null) return NotFound("Jugador no encontrado.");

        // Pasamos el id para que no se compare contra sí mismo
        var error = await Validar(jugador, id);
        if (error != null) return BadRequest(error);

        existente.Cedula = jugador.Cedula;
        existente.Nombres = jugador.Nombres;
        existente.FechaNacimiento = jugador.FechaNacimiento;
        existente.Apodo = jugador.Apodo;
        existente.NumeroCamiseta = jugador.NumeroCamiseta;
        existente.EquipoId = jugador.EquipoId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJugador(int id)
    {
        var jugador = await _context.Jugadores.FindAsync(id);
        if (jugador == null) return NotFound("Jugador no encontrado.");

        _context.Jugadores.Remove(jugador);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Devuelve el mensaje de error, o null si todo está bien.
    // idExcluir sirve en el PUT para no compararse contra uno mismo (en el POST queda en 0).
    private async Task<string?> Validar(Jugador j, int idExcluir = 0)
    {
        // Cédula única
        if (await _context.Jugadores.AnyAsync(x => x.Cedula == j.Cedula && x.Id != idExcluir))
            return "Ya existe un jugador con esa cédula.";

        // El equipo debe existir
        if (!await _context.Equipos.AnyAsync(e => e.Id == j.EquipoId))
            return "El equipo indicado no existe.";

        // Camiseta única dentro del equipo
        if (await _context.Jugadores.AnyAsync(x => x.EquipoId == j.EquipoId
                && x.NumeroCamiseta == j.NumeroCamiseta && x.Id != idExcluir))
            return "Ese número de camiseta ya está ocupado en este equipo.";

        return null;
    }
}
