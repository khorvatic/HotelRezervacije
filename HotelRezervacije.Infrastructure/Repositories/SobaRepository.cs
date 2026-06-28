using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class SobaRepository : GenericRepository<Soba>, ISobaRepository
    {
        public SobaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Soba> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Sobe
                .Include(s => s.TipSobe)
                .Include(s => s.Hotel)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Soba>> GetSlobodneSobeAsync(DateOnly datumOd, DateOnly datumDo)
        {
            return await _context.Sobe
                .Include(s => s.TipSobe)
                .Include(s => s.Hotel)
                .Where(s => !s.Rezervacije.Any(r => r.Status != StatusRezervacije.Otkazana
                        && r.DatumOd < datumDo && r.DatumDo < datumOd))
                .ToListAsync();
                
        }

        public async Task<IEnumerable<Soba>> GetSobeByHotelAsync(int hotelId)
        {
            return await _context.Sobe
                .Include(s => s.Hotel)
                .Include(s => s.TipSobe)
                .Where(s => s.HotelId == hotelId)
                .ToListAsync();
        }

        public async Task<Soba> GetByBrojSobeAndHotelIdAsync(string brojSobe, int hotelId)
        {
            return await _context.Sobe.FirstOrDefaultAsync(s => s.BrojSobe == brojSobe && s.HotelId == hotelId);
        }

    }
}
