using Microsoft.AspNetCore.Mvc;
using KlientService.Application.DTOs;
using KlientService.Application.Interfaces;

namespace KlientService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KlienciController : ControllerBase
{
    private readonly IKlientService _klientService;

    public KlienciController(IKlientService klientService)
    {
        _klientService = klientService;
    }

    // GET: api/klienci (zwraca tylko Id i Nazwisko przez DTO)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<KlientDto>>> GetAll()
    {
        var result = await _klientService.GetAllClientsAsync();
        return Ok(result);
    }

    // POST: api/klienci
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateKlientDto dto)
    {
        var id = await _klientService.CreateClientAsync(dto);
        return CreatedAtAction(nameof(Exists), new { id }, new { id });
    }

    // DELETE: api/klienci/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, [FromServices] IHttpClientFactory httpClientFactory)
    {
        var exists = await _klientService.ClientExistsAsync(id);
        if (!exists)
            return NotFound($"Klient o Id {id} nie istnieje.");

        // Usuń wszystkie zamówienia klienta w ZamowieniaService (niezrealizowane zwrócą towar na magazyn)
        var client = httpClientFactory.CreateClient("ZamowieniaService");
        await client.DeleteAsync($"api/zamowienia/client/{id}");

        await _klientService.DeleteClientAsync(id);
        return NoContent();
    }

    // GET: api/klienci/{id}/exists
    [HttpGet("{id:int}/exists")]
    public async Task<ActionResult<object>> Exists(int id)
    {
        var klient = await _klientService.GetByIdAsync(id);
        if (klient is null)
            return Ok(new { Id = id, Istnieje = false, Nazwisko = (string?)null });

        return Ok(new { Id = id, Istnieje = true, Nazwisko = klient.Nazwisko });
    }
}