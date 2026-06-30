using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Interfaces
{
    public interface IPlacanjeRepository : IGenericRepository<Placanje>
    {
         Task<Placanje> GetByRezervacijaIdAsync(int rezervacijaId);
    }
}
