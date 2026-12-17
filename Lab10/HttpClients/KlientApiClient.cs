using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http.Json;
using ZamowieniaService.Application.DTOs;
using ZamowieniaService.Application.Interfaces;

namespace ZamowieniaService.Infrastructure.HttpClients;

public class KlientApiClient : IKlientApiClient
{
    private readonly HttpClient _httpClient;

    public KlientApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ExternalKlientInfoDto> GetKlientInfoAsync(int idKlienta)
    {
        var response = await _httpClient.GetAsync($"api/klienci/{idKlienta}/exists");
        if (!response.IsSuccessStatusCode)
            return new ExternalKlientInfoDto(false, null);

        var data = await response.Content.ReadFromJsonAsync<ExternalKlientInfoDto>();
        return data ?? new ExternalKlientInfoDto(false, null);
    }
}