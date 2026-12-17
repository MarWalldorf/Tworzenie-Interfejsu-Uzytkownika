using Microsoft.EntityFrameworkCore;
using KlientService.Application.Interfaces;
using KlientService.Application.Services;
using KlientService.Domain.Interfaces;
using KlientService.Infrastructure.Data;
using KlientService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Rejestracja SQL Server
builder.Services.AddDbContext<KlientDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Rejestracja zale¿noœci (DI)
builder.Services.AddScoped<IKlientRepository, KlientRepository>();
builder.Services.AddScoped<IKlientService, KlientAppService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KlientDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();