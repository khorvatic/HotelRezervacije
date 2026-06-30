using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class PlacanjeRepository : GenericRepository<Placanje>, IPlacanjeRepository
    {
        public PlacanjeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Placanje> GetByRezervacijaIdAsync(int rezervacijaId)
        {
            return await _context.Placanja
                .Include(p => p.Rezervacija)
                .FirstOrDefaultAsync(p => p.RezervacijaId == rezervacijaId);
        }
    }
}
