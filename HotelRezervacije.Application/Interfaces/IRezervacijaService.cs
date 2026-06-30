using HotelRezervacije.Application.DTOs.Rezervacija;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface IRezervacijaService
    {
        Task<RezervacijaDto> GetByIdAsync(int id);
        Task<IEnumerable<RezervacijaDto>> GetByKorisnikAsync(int korisnikId);
        Task<RezervacijaDto> CreateRezervacijaAsync(CreateRezervacijaDto dto, int korisnikId);
        Task OtkaziRezervacijuAsync(int rezervacijaId, int korisnikId);
        Task<RezervacijaDto> UpdateRezervacijaAsync(int rezervacijaId, UpdateRezervacijaDto dto, int korisnikId);
    }
}
