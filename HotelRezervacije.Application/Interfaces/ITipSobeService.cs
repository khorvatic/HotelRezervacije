using HotelRezervacije.Application.DTOs.TipSobe;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface ITipSobeService
    {
        Task<TipSobeDto> GetTipSobeByIdAsync(int id);
        Task<IEnumerable<TipSobeDto>> GetAllTipSobeAsync();
        Task<TipSobeDto> CreateTipSobeAsync(CreateTipSobeDto tipSobeDto);
        Task<TipSobeDto> UpdateTipSobeAsync(int id, CreateTipSobeDto tipSobeDto);
        Task DeleteTipSobeAsync(int id);
    }
}
