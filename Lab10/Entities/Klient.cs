using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlientService.Domain.Entities;

public class Klient
{
    public int Id { get; set; }
    public string Nazwisko { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
}
