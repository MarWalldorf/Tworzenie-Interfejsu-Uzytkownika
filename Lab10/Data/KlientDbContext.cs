using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using KlientService.Domain.Entities;

namespace KlientService.Infrastructure.Data;

public class KlientDbContext : DbContext
{
    public KlientDbContext(DbContextOptions<KlientDbContext> options) : base(options) { }

    public DbSet<Klient> Klienci => Set<Klient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Klient>(entity =>
        {
            entity.ToTable("Klienci");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nazwisko).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Adres).IsRequired().HasMaxLength(300);
        });
    }
}
