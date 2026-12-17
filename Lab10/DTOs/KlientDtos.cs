using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlientService.Application.DTOs;

public record KlientDto(int Id, string Nazwisko);
public record CreateKlientDto(string Nazwisko, string Adres);
