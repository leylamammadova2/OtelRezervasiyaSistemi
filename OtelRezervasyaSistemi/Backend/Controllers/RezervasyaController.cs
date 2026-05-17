using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RezervasyaController : ControllerBase
{
    private readonly RezervasyaService _service;
    public RezervasyaController(RezervasyaService service) { _service = service; }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create(RezervasyaCreateDto dto)
    {
        try { return Ok(await _service.CreateAsync(dto)); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPatch("{id}/legvet")]
    public async Task<IActionResult> LegvEt(int id)
    {
        var result = await _service.LegvEtAsync(id);
        return result ? Ok("Rezervasiya legv edildi") : NotFound();
    }
}
