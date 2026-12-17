using Microsoft.AspNetCore.Mvc;
using TowarService.Application.DTOs;
using TowarService.Application.Interfaces;

namespace TowarService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TowaryController : ControllerBase
{
    private readonly ITowarService _towarService;

    public TowaryController(ITowarService towarService)
    {
        _towarService = towarService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TowarSummaryDto>>> GetAll()
    {
        var result = await _towarService.GetAllSummariesAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateTowarDto dto)
    {
        var id = await _towarService.CreateTowarAsync(dto);
        return CreatedAtAction(nameof(CheckAvailability), new { id }, new { id });
    }

    [HttpGet("{id:int}/availability")]
    public async Task<ActionResult<TowarAvailabilityDto>> CheckAvailability(int id)
    {
        var result = await _towarService.CheckAvailabilityAsync(id);
        return Ok(result);
    }

    [HttpPatch("{id:int}/quantity")]
    public async Task<IActionResult> UpdateQuantity(int id, [FromBody] UpdateQuantityDto dto)
    {
        if (dto.NowaIlosc < 0)
            return BadRequest("Ilość magazynowa nie może być ujemna.");

        var updated = await _towarService.UpdateQuantityAsync(id, dto.NowaIlosc);
        if (!updated)
            return NotFound($"Towar o Id {id} nie istnieje.");

        return NoContent();
    }
}
