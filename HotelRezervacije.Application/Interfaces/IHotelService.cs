using HotelRezervacije.Application.DTOs.Hotel;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface IHotelService
    {
        Task<IEnumerable<HotelDto>> GetAllAsync();
        Task<HotelDto> CreateAsync(CreateHotelDto hotelDto);
        Task<HotelDto> GetByIdAsync(int id);
        Task<HotelDto> Replace(CreateHotelDto hotelDto, int hotelId);
        Task DeleteAsync(int id);
    }
}
