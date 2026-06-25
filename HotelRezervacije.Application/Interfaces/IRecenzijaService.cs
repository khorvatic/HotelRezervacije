using HotelRezervacije.Application.DTOs.Recenzija;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface IRecenzijaService
    {
        Task<RecenzijaDto> GetRecenzijaByIdAsync(int id);
        Task<IEnumerable<RecenzijaDto>> GetAllRecenzijeZaKorisnikaAsync(int korisnikId);
        Task<IEnumerable<RecenzijaDto>> GetAllRecenzijeZaHotelAsync(int hotelId);
        Task<RecenzijaDto> CreateRecenzijaAsync(CreateRecenzijaDto createRecenzijaDto, int korisnikId);
        Task<RecenzijaDto> UpdateRecenzijaAsync(int id, UpdateRecenzijaDto recenzijaDto, int korisnikId);
        Task DeleteRecenzijaAsync(int id, int korisnikId);
    }
}
