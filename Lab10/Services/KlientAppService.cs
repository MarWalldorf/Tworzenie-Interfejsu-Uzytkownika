using KlientService.Application.DTOs;
using KlientService.Application.Interfaces;
using KlientService.Domain.Entities;
using KlientService.Domain.Interfaces;

namespace KlientService.Application.Services;

public class KlientAppService : IKlientService
{
    private readonly IKlientRepository _repository;

    public KlientAppService(IKlientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<KlientDto>> GetAllClientsAsync()
    {
        var klienci = await _repository.GetAllAsync();
        return klienci.Select(k => new KlientDto(k.Id, k.Nazwisko));
    }

    public async Task<KlientDto?> GetByIdAsync(int id)
    {
        var klient = await _repository.GetByIdAsync(id);
        if (klient is null)
            return null;

        return new KlientDto(klient.Id, klient.Nazwisko);
    }

    public async Task<int> CreateClientAsync(CreateKlientDto dto)
    {
        var klient = new Klient
        {
            Nazwisko = dto.Nazwisko,
            Adres = dto.Adres
        };

        var created = await _repository.AddAsync(klient);
        return created.Id;
    }

    public async Task<bool> DeleteClientAsync(int id)
    {
        var klient = await _repository.GetByIdAsync(id);
        if (klient is null)
            return false;

        await _repository.DeleteAsync(klient);
        return true;
    }

    public async Task<bool> ClientExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}