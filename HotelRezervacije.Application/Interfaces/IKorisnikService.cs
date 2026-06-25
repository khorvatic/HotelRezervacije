using HotelRezervacije.Application.DTOs.Korisnik;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface IKorisnikService
    {
        Task<KorisnikDto> RegisterAsync(CreateKorisnikDto korisnikDto);
        Task<KorisnikDto> GetByIdAsync(int id);
        Task<KorisnikDto> UpdateAsync(int id, UpdateKorisnikDto korisnikDto, int trazeniKorisnikId);
    }
}
