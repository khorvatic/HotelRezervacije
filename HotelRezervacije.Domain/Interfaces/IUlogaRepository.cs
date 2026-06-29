using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Interfaces
{
    public interface IUlogaRepository : IGenericRepository<Uloga>
    {
        Task<Uloga> GetByNazivAsync(string naziv);
    }
}
