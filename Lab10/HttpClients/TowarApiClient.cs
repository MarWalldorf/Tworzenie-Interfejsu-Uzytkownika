using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http.Json;
using ZamowieniaService.Application.DTOs;
using ZamowieniaService.Application.Interfaces;

namespace ZamowieniaService.Infrastructure.HttpClients;

public class TowarApiClient : ITowarApiClient
{
    private readonly HttpClient _httpClient;

    public TowarApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ExternalTowarInfoDto> GetTowarInfoAsync(int idTowaru)
    {
        var response = await _httpClient.GetAsync($"api/towary/{idTowaru}/availability");
        if (!response.IsSuccessStatusCode)
            return new ExternalTowarInfoDto(false, null, null, null);

        var data = await response.Content.ReadFromJsonAsync<ExternalTowarInfoDto>();
        return data ?? new ExternalTowarInfoDto(false, null, null, null);
    }

    public async Task<bool> UpdateQuantityAsync(int idTowaru, int nowaIlosc)
    {
        var response = await _httpClient.PatchAsJsonAsync(
            $"api/towary/{idTowaru}/quantity",
            new { NowaIlosc = nowaIlosc });

        return response.IsSuccessStatusCode;
    }
}