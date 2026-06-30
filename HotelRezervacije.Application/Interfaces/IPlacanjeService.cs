using HotelRezervacije.Application.DTOs.Placanje;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface IPlacanjeService
    {
        Task<PlacanjeDto> CreatePlacanjeAsync(CreatePlacanjeDto dto, int korisnikId);
        Task<PlacanjeDto> GetByRezervacijaIdAsync(int rezervacijaId, int korisnikId);
    }
}
