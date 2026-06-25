using HotelRezervacije.Application.DTOs.Usluga;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface IUslugaService
    {
        Task<UslugaDto> GetUslugaByIdAsync(int id);
        Task<IEnumerable<UslugaDto>> GetAllUslugeAsync();
        Task<UslugaDto> CreateUslugaAsync(CreateUslugaDto uslugaDto);
        Task<UslugaDto> UpdateUslugaAsync(int id, CreateUslugaDto uslugaDto);
        Task DeleteUslugaAsync(int id);
    }
}
