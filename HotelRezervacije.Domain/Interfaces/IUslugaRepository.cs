using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Interfaces
{
    public interface IUslugaRepository : IGenericRepository<Usluga>
    {
        Task<Usluga> GetByNazivAndCijenaAsync(string naziv, decimal cijena);
    }
}
