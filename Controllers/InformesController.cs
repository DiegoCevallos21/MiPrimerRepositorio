using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampeonatoFutbol.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InformesController : ControllerBase
{
    private readonly LigaUTNContext _context;

    public InformesController(LigaUTNContext context)
    {
        _context = context;
    }

    // POST: api/informes
    [HttpPost]
    public async Task<ActionResult<Informe>> PostInforme(Informe informe)
    {
        // 1. Validar que el partido exista
        var partido = await _context.Partidos.FindAsync(informe.PartidoId);
        if (partido == null) return NotFound("El partido no existe.");

        // 2. Regla: Un partido tiene un ÚNICO informe
        bool yaTieneInforme = await _context.Informes.AnyAsync(i => i.PartidoId == informe.PartidoId);
        if (yaTieneInforme)
            return BadRequest("Este partido ya tiene un informe registrado.");

        _context.Informes.Add(informe);
        await _context.SaveChangesAsync();

        return Ok(informe);
    }
}
