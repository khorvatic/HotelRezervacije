using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class RecenzijaRepository : GenericRepository<Recenzija>, IRecenzijaRepository
    {
        public RecenzijaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Recenzija> GetRecenzijaByKorisnikAndHotelAsync(int korisnikId, int hotelId)
            => await _context.Recenzije.FirstOrDefaultAsync(r => r.KorisnikId == korisnikId && r.HotelId == hotelId);

        public async Task<IEnumerable<Recenzija>> GetAllByHotelAsync(int hotelId)
        {
            return await _context.Recenzije
                .Where(r => r.HotelId == hotelId)
                .Include(r => r.Hotel)
                .Include(r => r.Korisnik)
                .ToListAsync();
        }

        public async Task<IEnumerable<Recenzija>> GetAllByKorisnikAsync(int korisnikId)
        {
            return await _context.Recenzije
                .Where(r => r.KorisnikId == korisnikId)
                .Include(r => r.Korisnik)
                .Include(r => r.Hotel)
                .ToListAsync();
        }

        public async Task<Recenzija> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Recenzije
                .Include(r => r.Korisnik)
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
