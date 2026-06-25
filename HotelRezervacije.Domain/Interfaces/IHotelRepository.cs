using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Interfaces
{
    public interface IHotelRepository : IGenericRepository<Hotel>
    {
        Task<Hotel> GetByNazivAsync(string naziv);
    }
}
