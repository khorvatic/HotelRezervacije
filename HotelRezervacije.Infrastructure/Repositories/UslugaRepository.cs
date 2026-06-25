using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class UslugaRepository : GenericRepository<Usluga>, IUslugaRepository
    {
        public UslugaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Usluga> GetByNazivAndCijenaAsync(string naziv, decimal cijena)
            => await _context.Usluge.FirstOrDefaultAsync(u => u.Naziv == naziv && u.Cijena == cijena);
    }
}
