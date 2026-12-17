using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ZamowieniaService.Application.DTOs;
using ZamowieniaService.Application.Interfaces;
using ZamowieniaService.Domain.Entities;
using ZamowieniaService.Domain.Interfaces;

namespace ZamowieniaService.Application.Services;

public class ZamowienieAppService : IZamowienieService
{
    private readonly IZamowienieRepository _repository;
    private readonly ITowarApiClient _towarClient;
    private readonly IKlientApiClient _klientClient;

    public ZamowienieAppService(
        IZamowienieRepository repository,
        ITowarApiClient towarClient,
        IKlientApiClient klientClient)
    {
        _repository = repository;
        _towarClient = towarClient;
        _klientClient = klientClient;
    }

    public async Task<(bool Success, string? Error, int? Id)> CreateAsync(CreateZamowienieDto dto)
    {
        if (dto.Ilosc <= 0)
            return (false, "Ilość musi być większa od zera.", null);

        var klientInfo = await _klientClient.GetKlientInfoAsync(dto.IdKlienta);
        if (!klientInfo.Istnieje || string.IsNullOrEmpty(klientInfo.Nazwisko))
            return (false, $"Klient o Id {dto.IdKlienta} nie istnieje.", null);

        var towarInfo = await _towarClient.GetTowarInfoAsync(dto.IdTowaru);
        if (!towarInfo.Istnieje || towarInfo.IloscMagazynowa is null || string.IsNullOrEmpty(towarInfo.Nazwa))
            return (false, $"Towar o Id {dto.IdTowaru} nie istnieje.", null);

        if (towarInfo.IloscMagazynowa.Value < dto.Ilosc)
            return (false, $"Brak wystarczającej ilości towaru (dostępne: {towarInfo.IloscMagazynowa.Value}).", null);

        var nowaIlosc = towarInfo.IloscMagazynowa.Value - dto.Ilosc;
        var updated = await _towarClient.UpdateQuantityAsync(dto.IdTowaru, nowaIlosc);
        if (!updated)
            return (false, "Nie udało się zaktualizować stanu magazynowego w TowarService.", null);

        var zamowienie = new Zamowienie
        {
            IdTowaru = dto.IdTowaru,
            NazwaTowaru = towarInfo.Nazwa,
            IdKlienta = dto.IdKlienta,
            NazwiskoKlienta = klientInfo.Nazwisko,
            Ilosc = dto.Ilosc,
            Zrealizowane = false
        };

        var created = await _repository.AddAsync(zamowienie);
        return (true, null, created.Id);
    }

    public async Task<(bool Success, string? Error)> MarkAsFulfilledAsync(int id)
    {
        var zamowienie = await _repository.GetByIdAsync(id);
        if (zamowienie is null)
            return (false, $"Zamówienie o Id {id} nie istnieje.");

        zamowienie.Zrealizowane = true;
        await _repository.UpdateAsync(zamowienie);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> CancelAsync(int id)
    {
        var zamowienie = await _repository.GetByIdAsync(id);
        if (zamowienie is null)
            return (false, $"Zamówienie o Id {id} nie istnieje.");

        if (!zamowienie.Zrealizowane)
        {
            var towarInfo = await _towarClient.GetTowarInfoAsync(zamowienie.IdTowaru);
            if (towarInfo.Istnieje && towarInfo.IloscMagazynowa is not null)
            {
                await _towarClient.UpdateQuantityAsync(
                    zamowienie.IdTowaru,
                    towarInfo.IloscMagazynowa.Value + zamowienie.Ilosc);
            }
        }

        await _repository.DeleteAsync(zamowienie);
        return (true, null);
    }

    public async Task<IEnumerable<UnfulfilledZamowienieDto>> GetUnfulfilledAsync()
    {
        var list = await _repository.GetUnfulfilledAsync();
        return list.Select(z => new UnfulfilledZamowienieDto(z.Id, z.NazwaTowaru, z.NazwiskoKlienta, z.Ilosc));
    }

    public async Task<IEnumerable<FulfilledZamowienieDto>> GetFulfilledAsync()
    {
        var list = await _repository.GetFulfilledAsync();
        return list.Select(z => new FulfilledZamowienieDto(z.NazwaTowaru, z.NazwiskoKlienta, z.Ilosc));
    }

    public async Task<ZamowienieDetailsDto?> GetDetailsAsync(int id)
    {
        var zamowienie = await _repository.GetByIdAsync(id);
        if (zamowienie is null)
            return null;

        var towarInfo = await _towarClient.GetTowarInfoAsync(zamowienie.IdTowaru);
        var cena = towarInfo.Cena ?? 0m;
        return new ZamowienieDetailsDto(zamowienie.NazwaTowaru, zamowienie.NazwiskoKlienta, cena * zamowienie.Ilosc);
    }

    public async Task DeleteAllForClientAsync(int idKlienta)
    {
        var zamowienia = (await _repository.GetByClientIdAsync(idKlienta)).ToList();
        if (zamowienia.Count == 0)
            return;

        foreach (var z in zamowienia.Where(x => !x.Zrealizowane))
        {
            var towarInfo = await _towarClient.GetTowarInfoAsync(z.IdTowaru);
            if (towarInfo.Istnieje && towarInfo.IloscMagazynowa is not null)
            {
                await _towarClient.UpdateQuantityAsync(
                    z.IdTowaru,
                    towarInfo.IloscMagazynowa.Value + z.Ilosc);
            }
        }

        await _repository.DeleteRangeAsync(zamowienia);
    }
}