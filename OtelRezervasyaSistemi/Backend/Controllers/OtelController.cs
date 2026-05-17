using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OtelController : ControllerBase
{
    private readonly AppDbContext _context;
    public OtelController(AppDbContext context) { _context = context; }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _context.Oteller.Include(o => o.Otaqlar).ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var otel = await _context.Oteller.Include(o => o.Otaqlar).FirstOrDefaultAsync(o => o.Id == id);
        return otel == null ? NotFound() : Ok(otel);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Otel otel)
    {
        _context.Oteller.Add(otel);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = otel.Id }, otel);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Otel otel)
    {
        if (id != otel.Id) return BadRequest();
        _context.Entry(otel).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var otel = await _context.Oteller.FindAsync(id);
        if (otel == null) return NotFound();
        _context.Oteller.Remove(otel);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
