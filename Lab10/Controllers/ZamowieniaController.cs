using Microsoft.AspNetCore.Mvc;
using ZamowieniaService.Application.DTOs;
using ZamowieniaService.Application.Interfaces;

namespace ZamowieniaService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ZamowieniaController : ControllerBase
{
    private readonly IZamowienieService _zamowienieService;

    public ZamowieniaController(IZamowienieService zamowienieService)
    {
        _zamowienieService = zamowienieService;
    }

    // POST: api/zamowienia
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateZamowienieDto dto)
    {
        var (success, error, id) = await _zamowienieService.CreateAsync(dto);
        if (!success)
            return BadRequest(error);

        return CreatedAtAction(nameof(GetDetails), new { id }, new { id });
    }

    // PATCH: api/zamowienia/{id}/fulfill
    [HttpPatch("{id:int}/fulfill")]
    public async Task<IActionResult> MarkAsFulfilled(int id)
    {
        var (success, error) = await _zamowienieService.MarkAsFulfilledAsync(id);
        if (!success)
            return NotFound(error);

        return NoContent();
    }

    // DELETE: api/zamowienia/{id} (anulowanie zamówienia)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var (success, error) = await _zamowienieService.CancelAsync(id);
        if (!success)
            return NotFound(error);

        return NoContent();
    }

    // GET: api/zamowienia/unfulfilled
    [HttpGet("unfulfilled")]
    public async Task<ActionResult<IEnumerable<UnfulfilledZamowienieDto>>> GetUnfulfilled()
        => Ok(await _zamowienieService.GetUnfulfilledAsync());

    // GET: api/zamowienia/fulfilled
    [HttpGet("fulfilled")]
    public async Task<ActionResult<IEnumerable<FulfilledZamowienieDto>>> GetFulfilled()
        => Ok(await _zamowienieService.GetFulfilledAsync());

    // GET: api/zamowienia/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ZamowienieDetailsDto>> GetDetails(int id)
    {
        var result = await _zamowienieService.GetDetailsAsync(id);
        if (result is null)
            return NotFound($"Zamówienie o Id {id} nie istnieje.");

        return Ok(result);
    }

    // DELETE: api/zamowienia/client/{idKlienta}
    [HttpDelete("client/{idKlienta:int}")]
    public async Task<IActionResult> DeleteByClient(int idKlienta)
    {
        await _zamowienieService.DeleteAllForClientAsync(idKlienta);
        return NoContent();
    }
}