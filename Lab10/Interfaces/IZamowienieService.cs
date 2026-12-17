using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ZamowieniaService.Application.DTOs;

namespace ZamowieniaService.Application.Interfaces;

public interface IZamowienieService
{
    Task<(bool Success, string? Error, int? Id)> CreateAsync(CreateZamowienieDto dto);
    Task<(bool Success, string? Error)> MarkAsFulfilledAsync(int id);
    Task<(bool Success, string? Error)> CancelAsync(int id);
    Task<IEnumerable<UnfulfilledZamowienieDto>> GetUnfulfilledAsync();
    Task<IEnumerable<FulfilledZamowienieDto>> GetFulfilledAsync();
    Task<ZamowienieDetailsDto?> GetDetailsAsync(int id);
    Task DeleteAllForClientAsync(int idKlienta);
}