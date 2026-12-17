using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using TowarService.Domain.Entities;

namespace TowarService.Infrastructure.Data;

public class TowarDbContext : DbContext
{
    public TowarDbContext(DbContextOptions<TowarDbContext> options) : base(options) { }

    public DbSet<Towar> Towary => Set<Towar>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Towar>(entity =>
        {
            entity.ToTable("Towary");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nazwa).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Cena).HasColumnType("decimal(18,2)");
        });
    }
}
