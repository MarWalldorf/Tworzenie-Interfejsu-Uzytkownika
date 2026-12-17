using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using ZamowieniaService.Domain.Entities;

namespace ZamowieniaService.Infrastructure.Data;

public class ZamowieniaDbContext : DbContext
{
    public ZamowieniaDbContext(DbContextOptions<ZamowieniaDbContext> options) : base(options) { }

    public DbSet<Zamowienie> Zamowienia => Set<Zamowienie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Zamowienie>(entity =>
        {
            entity.ToTable("Zamowienia");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NazwaTowaru).IsRequired().HasMaxLength(200);
            entity.Property(e => e.NazwiskoKlienta).IsRequired().HasMaxLength(150);
        });
    }
}