using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Interfaces
{
    public interface ITipSobeRepository : IGenericRepository<TipSobe>
    {
        Task<TipSobe> GetByNazivAndKapacitetAsync(string naziv, int kapacitet);
    }
}
