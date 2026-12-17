using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZamowieniaService.Application.DTOs;

public record CreateZamowienieDto(int IdTowaru, int IdKlienta, int Ilosc);

public record UnfulfilledZamowienieDto(int Id, string NazwaTowaru, string NazwiskoKlienta, int Ilosc);

public record FulfilledZamowienieDto(string NazwaTowaru, string NazwiskoKlienta, int Ilosc);

public record ZamowienieDetailsDto(string NazwaTowaru, string NazwiskoKlienta, decimal Wartosc);

public record ExternalTowarInfoDto(bool Istnieje, string? Nazwa, decimal? Cena, int? IloscMagazynowa);
public record ExternalKlientInfoDto(bool Istnieje, string? Nazwisko);