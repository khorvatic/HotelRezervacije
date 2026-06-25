using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class TipSobeRepository : GenericRepository<TipSobe>, ITipSobeRepository
    {
        public TipSobeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<TipSobe> GetByNazivAndKapacitetAsync(string naziv, int kapacitet)
            => await _context.TipoviSoba.FirstOrDefaultAsync(t => t.Naziv == naziv && t.Kapacitet == kapacitet);
    }
}
