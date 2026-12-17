using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using KlientService.Domain.Entities;

namespace KlientService.Domain.Interfaces;

public interface IKlientRepository
{
    Task<IEnumerable<Klient>> GetAllAsync();
    Task<Klient?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<Klient> AddAsync(Klient klient);
    Task DeleteAsync(Klient klient);
}
