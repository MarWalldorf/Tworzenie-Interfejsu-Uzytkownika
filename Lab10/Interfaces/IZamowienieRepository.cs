using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ZamowieniaService.Domain.Entities;

namespace ZamowieniaService.Domain.Interfaces;

public interface IZamowienieRepository
{
    Task<Zamowienie?> GetByIdAsync(int id);
    Task<IEnumerable<Zamowienie>> GetUnfulfilledAsync();
    Task<IEnumerable<Zamowienie>> GetFulfilledAsync();
    Task<IEnumerable<Zamowienie>> GetByClientIdAsync(int idKlienta);
    Task<Zamowienie> AddAsync(Zamowienie zamowienie);
    Task UpdateAsync(Zamowienie zamowienie);
    Task DeleteAsync(Zamowienie zamowienie);
    Task DeleteRangeAsync(IEnumerable<Zamowienie> zamowienia);
}
