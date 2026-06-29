using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class UlogaRepository : GenericRepository<Uloga>, IUlogaRepository
    {
        public UlogaRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Uloga> GetByNazivAsync(string naziv)
        {
            return await _context.Uloge.FirstOrDefaultAsync(u => u.Naziv == naziv);
        }
    }
}
