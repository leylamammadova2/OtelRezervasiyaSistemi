using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MusteriController : ControllerBase
{
    private readonly AppDbContext _context;
    public MusteriController(AppDbContext context) { _context = context; }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _context.Musteriler.Select(m => new { m.Id, m.Ad, m.Soyad, m.Email, m.Telefon }).ToListAsync());

    [HttpPost("qeydiyyat")]
    public async Task<IActionResult> Qeydiyyat(Musteri musteri)
    {
        if (await _context.Musteriler.AnyAsync(m => m.Email == musteri.Email))
            return BadRequest("Bu email artiq qeydiyyatdan kecib");

        musteri.SifreHash = BCrypt.Net.BCrypt.HashPassword(musteri.SifreHash);
        _context.Musteriler.Add(musteri);
        await _context.SaveChangesAsync();
        return Ok(new { musteri.Id, musteri.Ad, musteri.Email });
    }
}
