using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampeonatoFutbol.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ArbitrosController : ControllerBase
{
    private readonly LigaUTNContext _context;

    public ArbitrosController(LigaUTNContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Arbitro>>> GetArbitros()
    {
        return await _context.Arbitros.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Arbitro>> GetArbitro(int id)
    {
        var arbitro = await _context.Arbitros.FindAsync(id);
        if (arbitro == null) return NotFound("Árbitro no encontrado.");
        return Ok(arbitro);
    }

    [HttpPost]
    public async Task<ActionResult<Arbitro>> PostArbitro(Arbitro arbitro)
    {
        _context.Arbitros.Add(arbitro);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetArbitro), new { id = arbitro.Id }, arbitro);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutArbitro(int id, Arbitro arbitro)
    {
        if (id != arbitro.Id)
            return BadRequest("El Id de la ruta no coincide con el del cuerpo.");

        var existente = await _context.Arbitros.FindAsync(id);
        if (existente == null) return NotFound("Árbitro no encontrado.");

        existente.Nombre = arbitro.Nombre;
        existente.Categoria = arbitro.Categoria;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArbitro(int id)
    {
        var arbitro = await _context.Arbitros.FindAsync(id);
        if (arbitro == null) return NotFound("Árbitro no encontrado.");

        _context.Arbitros.Remove(arbitro);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}