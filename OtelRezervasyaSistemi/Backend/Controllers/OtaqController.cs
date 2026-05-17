using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OtaqController : ControllerBase
{
    private readonly AppDbContext _context;
    public OtaqController(AppDbContext context) { _context = context; }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _context.Otaqlar.Include(o => o.Otel).ToListAsync());

    [HttpGet("movcud")]
    public async Task<IActionResult> GetMovcud() =>
        Ok(await _context.Otaqlar.Where(o => o.MovcudMu).Include(o => o.Otel).ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var otaq = await _context.Otaqlar.Include(o => o.Otel).FirstOrDefaultAsync(o => o.Id == id);
        return otaq == null ? NotFound() : Ok(otaq);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Otaq otaq)
    {
        _context.Otaqlar.Add(otaq);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = otaq.Id }, otaq);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var otaq = await _context.Otaqlar.FindAsync(id);
        if (otaq == null) return NotFound();
        _context.Otaqlar.Remove(otaq);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
