using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControleDeProducao.Models;
using ControleDeProducao.Data;

namespace ControleDeProducao.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransformadoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public TransformadoresController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transformador>>> GetTransformadores()
    {
        return await _context.Transformadores.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Transformador>> PostTransformador(Transformador transformador)
    {
        _context.Transformadores.Add(transformador);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTransformadores), new { id = transformador.Id }, transformador);
    }
}