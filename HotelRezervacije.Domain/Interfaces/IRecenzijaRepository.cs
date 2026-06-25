using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Interfaces
{
    public interface IRecenzijaRepository : IGenericRepository<Recenzija>
    {
        Task<Recenzija> GetRecenzijaByKorisnikAndHotelAsync(int korisnikId, int hotelId);
        Task<IEnumerable<Recenzija>> GetAllByHotelAsync(int hotelId);
        Task<IEnumerable<Recenzija>> GetAllByKorisnikAsync(int korisnikId);
        Task<Recenzija> GetByIdWithDetailsAsync(int id);
    }
}
