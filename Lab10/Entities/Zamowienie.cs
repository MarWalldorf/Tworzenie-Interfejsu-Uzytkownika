using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZamowieniaService.Domain.Entities;

public class Zamowienie
{
    public int Id { get; set; }
    public int IdTowaru { get; set; }
    public string NazwaTowaru { get; set; } = string.Empty;
    public int IdKlienta { get; set; }
    public string NazwiskoKlienta { get; set; } = string.Empty;
    public int Ilosc { get; set; }
    public bool Zrealizowane { get; set; }
}