using KlientService.Application.DTOs;

namespace KlientService.Application.Interfaces;

public interface IKlientService
{
    Task<IEnumerable<KlientDto>> GetAllClientsAsync();
    Task<KlientDto?> GetByIdAsync(int id);
    Task<int> CreateClientAsync(CreateKlientDto dto);
    Task<bool> DeleteClientAsync(int id);
    Task<bool> ClientExistsAsync(int id);
}