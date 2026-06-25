using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class HotelRepository : GenericRepository<Hotel>, IHotelRepository
    {
        public HotelRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Hotel> GetByNazivAsync(string naziv)
        {
            return await _context.Hoteli.FirstOrDefaultAsync(h => h.Naziv == naziv);
        }
    }
}
