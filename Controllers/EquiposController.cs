using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampeonatoFutbol.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EquiposController : ControllerBase
{
    private readonly LigaUTNContext _context;

    public EquiposController(LigaUTNContext context)
    {
        _context = context;
    }

    // GET: api/equipos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Equipo>>> GetEquipos()
    {
        return await _context.Equipos.ToListAsync();
    }

    // GET: api/equipos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Equipo>> GetEquipo(int id)
    {
        var equipo = await _context.Equipos.FindAsync(id);
        if (equipo == null) return NotFound("Equipo no encontrado.");
        return Ok(equipo);
    }

    // POST: api/equipos
    [HttpPost]
    public async Task<ActionResult<Equipo>> PostEquipo(Equipo equipo)
    {
        // Validar nombre único
        bool nombreExiste = await _context.Equipos.AnyAsync(e => e.Nombre == equipo.Nombre);
        if (nombreExiste)
            return BadRequest("Ya existe un equipo con ese nombre.");

        _context.Equipos.Add(equipo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEquipo), new { id = equipo.Id }, equipo);
    }

    // PUT: api/equipos/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEquipo(int id, Equipo equipo)
    {
        if (id != equipo.Id)
            return BadRequest("El Id de la ruta no coincide con el del cuerpo.");

        var existente = await _context.Equipos.FindAsync(id);
        if (existente == null)
            return NotFound("Equipo no encontrado.");

        // Validar nombre único excluyendo al propio equipo
        bool nombreExiste = await _context.Equipos.AnyAsync(e => e.Nombre == equipo.Nombre && e.Id != id);
        if (nombreExiste)
            return BadRequest("Ya existe otro equipo con ese nombre.");

        existente.Nombre = equipo.Nombre;
        existente.Facultad = equipo.Facultad;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/equipos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipo(int id)
    {
        var equipo = await _context.Equipos.FindAsync(id);
        if (equipo == null) return NotFound("Equipo no encontrado.");

        _context.Equipos.Remove(equipo);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}