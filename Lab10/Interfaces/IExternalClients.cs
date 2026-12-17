using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ZamowieniaService.Application.DTOs;

namespace ZamowieniaService.Application.Interfaces;

public interface ITowarApiClient
{
    Task<ExternalTowarInfoDto> GetTowarInfoAsync(int idTowaru);
    Task<bool> UpdateQuantityAsync(int idTowaru, int nowaIlosc);
}

public interface IKlientApiClient
{
    Task<ExternalKlientInfoDto> GetKlientInfoAsync(int idKlienta);
}
