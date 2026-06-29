using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class KorisnikRepository : GenericRepository<Korisnik>, IKorisnikRepository
    {
        public KorisnikRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Korisnik> GetByEmailAsync(string email)
        {
            return await _context.Korisnici.FirstOrDefaultAsync(k => k.Email == email);
        }

        public async Task<Korisnik> GetByEmailWithRolesAsync(string email)
        {
            return await _context.Korisnici
                .Include(k => k.KorisnikUloge)
                    .ThenInclude(ku => ku.Uloga)
                .FirstOrDefaultAsync(k => k.Email == email);
        }
    }
}
