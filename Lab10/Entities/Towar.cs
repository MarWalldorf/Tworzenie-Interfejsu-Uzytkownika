using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowarService.Domain.Entities;

public class Towar
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public decimal Cena { get; set; }
    public int IloscMagazynowa { get; set; }
}