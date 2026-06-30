using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class RezervacijaRepository : GenericRepository<Rezervacija>, IRezervacijaRepository
    {
        public RezervacijaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Rezervacija>> GetByKorisnikIdAsync(int korisnikId)
        {
            return await _context.Rezervacije
                .Include(r => r.Korisnik)
                .Include(r => r.Soba)
                    .ThenInclude(s => s.Hotel)
                .Include(r => r.Soba)
                    .ThenInclude(s => s.TipSobe)
                .Where(r => r.KorisnikId == korisnikId)
                .ToListAsync();
        }

        public async Task<bool> PostojiPreklapajucaRezervacijaAsync(int sobaId, DateOnly datumOd, DateOnly datumDo, int? excludeRezervacijaId = null)
        {
            return await _context.Rezervacije.AnyAsync(r =>
                r.SobaId == sobaId &&
                r.Status != StatusRezervacije.Otkazana &&
                r.DatumOd < datumDo && r.DatumDo > datumOd &&
                (excludeRezervacijaId == null || r.Id != excludeRezervacijaId));
        }
    }
}
