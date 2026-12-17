using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TowarService.Domain.Entities;

namespace TowarService.Domain.Interfaces;

public interface ITowarRepository
{
    Task<IEnumerable<Towar>> GetAllAsync();
    Task<Towar?> GetByIdAsync(int id);
    Task<Towar> AddAsync(Towar towar);
    Task UpdateAsync(Towar towar);
}