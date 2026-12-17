using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowarService.Application.DTOs;

public record TowarSummaryDto(int Id, string Nazwa);
public record CreateTowarDto(string Nazwa, decimal Cena, int IloscMagazynowa);
public record TowarAvailabilityDto(bool Istnieje, string? Nazwa, decimal? Cena, int? IloscMagazynowa);
public record UpdateQuantityDto(int NowaIlosc);
