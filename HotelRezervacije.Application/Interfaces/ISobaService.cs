using HotelRezervacije.Application.DTOs.Soba;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface ISobaService
    {
        Task<SobaDto> GetSobaByIdAsync(int id);
        Task<IEnumerable<SobaDto>> GetSobeByHotelAsync(int hotelId);
        Task<IEnumerable<SobaDto>> GetSlobodneSobeAsync(DateOnly datumOd, DateOnly datumDo);
        Task<SobaDto> CreateSobaAsync(CreateSobaDto sobaDto);
        Task<SobaDto> UpdateSobaAsync(int id, CreateSobaDto sobaDto);
        Task DeleteSobaAsync(int id);
    }
}
