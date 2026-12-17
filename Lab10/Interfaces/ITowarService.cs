using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TowarService.Application.DTOs;

namespace TowarService.Application.Interfaces;

public interface ITowarService
{
    Task<IEnumerable<TowarSummaryDto>> GetAllSummariesAsync();
    Task<int> CreateTowarAsync(CreateTowarDto dto);
    Task<TowarAvailabilityDto> CheckAvailabilityAsync(int id);
    Task<bool> UpdateQuantityAsync(int id, int nowaIlosc);
}