using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using TowarService.Domain.Entities;
using TowarService.Domain.Interfaces;
using TowarService.Infrastructure.Data;

namespace TowarService.Infrastructure.Repositories;

public class TowarRepository : ITowarRepository
{
    private readonly TowarDbContext _context;

    public TowarRepository(TowarDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Towar>> GetAllAsync()
        => await _context.Towary.AsNoTracking().ToListAsync();

    public async Task<Towar?> GetByIdAsync(int id)
        => await _context.Towary.FindAsync(id);

    public async Task<Towar> AddAsync(Towar towar)
    {
        _context.Towary.Add(towar);
        await _context.SaveChangesAsync();
        return towar;
    }

    public async Task UpdateAsync(Towar towar)
    {
        _context.Towary.Update(towar);
        await _context.SaveChangesAsync();
    }
}
