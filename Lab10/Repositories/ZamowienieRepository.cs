using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using ZamowieniaService.Domain.Entities;
using ZamowieniaService.Domain.Interfaces;
using ZamowieniaService.Infrastructure.Data;

namespace ZamowieniaService.Infrastructure.Repositories;

public class ZamowienieRepository : IZamowienieRepository
{
    private readonly ZamowieniaDbContext _context;

    public ZamowienieRepository(ZamowieniaDbContext context)
    {
        _context = context;
    }

    public async Task<Zamowienie?> GetByIdAsync(int id)
        => await _context.Zamowienia.FindAsync(id);

    public async Task<IEnumerable<Zamowienie>> GetUnfulfilledAsync()
        => await _context.Zamowienia.AsNoTracking().Where(z => !z.Zrealizowane).ToListAsync();

    public async Task<IEnumerable<Zamowienie>> GetFulfilledAsync()
        => await _context.Zamowienia.AsNoTracking().Where(z => z.Zrealizowane).ToListAsync();

    public async Task<IEnumerable<Zamowienie>> GetByClientIdAsync(int idKlienta)
        => await _context.Zamowienia.Where(z => z.IdKlienta == idKlienta).ToListAsync();

    public async Task<Zamowienie> AddAsync(Zamowienie zamowienie)
    {
        _context.Zamowienia.Add(zamowienie);
        await _context.SaveChangesAsync();
        return zamowienie;
    }

    public async Task UpdateAsync(Zamowienie zamowienie)
    {
        _context.Zamowienia.Update(zamowienie);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Zamowienie zamowienie)
    {
        _context.Zamowienia.Remove(zamowienie);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteRangeAsync(IEnumerable<Zamowienie> zamowienia)
    {
        _context.Zamowienia.RemoveRange(zamowienia);
        await _context.SaveChangesAsync();
    }
}
