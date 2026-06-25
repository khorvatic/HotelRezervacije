using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Interfaces
{
    public interface IRezervacijaRepository : IGenericRepository<Rezervacija>
    {
        Task<IEnumerable<Rezervacija>> GetByKorisnikIdAsync(int korisnikId);
    }
}
