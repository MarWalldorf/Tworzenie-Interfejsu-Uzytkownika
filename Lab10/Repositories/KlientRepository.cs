using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using KlientService.Domain.Entities;
using KlientService.Domain.Interfaces;
using KlientService.Infrastructure.Data;

namespace KlientService.Infrastructure.Repositories;

public class KlientRepository : IKlientRepository
{
    private readonly KlientDbContext _context;

    public KlientRepository(KlientDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Klient>> GetAllAsync()
        => await _context.Klienci.AsNoTracking().ToListAsync();

    public async Task<Klient?> GetByIdAsync(int id)
        => await _context.Klienci.FindAsync(id);

    public async Task<bool> ExistsAsync(int id)
        => await _context.Klienci.AnyAsync(k => k.Id == id);

    public async Task<Klient> AddAsync(Klient klient)
    {
        _context.Klienci.Add(klient);
        await _context.SaveChangesAsync();
        return klient;
    }

    public async Task DeleteAsync(Klient klient)
    {
        _context.Klienci.Remove(klient);
        await _context.SaveChangesAsync();
    }
}
