using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TowarService.Application.DTOs;
using TowarService.Application.Interfaces;
using TowarService.Domain.Entities;
using TowarService.Domain.Interfaces;

namespace TowarService.Application.Services;

public class TowarAppService : ITowarService
{
    private readonly ITowarRepository _repository;

    public TowarAppService(ITowarRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TowarSummaryDto>> GetAllSummariesAsync()
    {
        var towary = await _repository.GetAllAsync();
        return towary.Select(t => new TowarSummaryDto(t.Id, t.Nazwa));
    }

    public async Task<int> CreateTowarAsync(CreateTowarDto dto)
    {
        var towar = new Towar
        {
            Nazwa = dto.Nazwa,
            Cena = dto.Cena,
            IloscMagazynowa = dto.IloscMagazynowa
        };

        var created = await _repository.AddAsync(towar);
        return created.Id;
    }

    public async Task<TowarAvailabilityDto> CheckAvailabilityAsync(int id)
    {
        var towar = await _repository.GetByIdAsync(id);
        if (towar is null)
            return new TowarAvailabilityDto(false, null, null, null);

        return new TowarAvailabilityDto(true, towar.Nazwa, towar.Cena, towar.IloscMagazynowa);
    }

    public async Task<bool> UpdateQuantityAsync(int id, int nowaIlosc)
    {
        var towar = await _repository.GetByIdAsync(id);
        if (towar is null)
            return false;

        towar.IloscMagazynowa = nowaIlosc;
        await _repository.UpdateAsync(towar);
        return true;
    }
}
