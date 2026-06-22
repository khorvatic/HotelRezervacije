using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using ToListAsyncMethod = Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions;

namespace HotelRezervacije.Infrastructure.Repositories
{
    public class SobaRepository : GenericRepository<Soba>, ISobaRepository
    {
        public SobaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Soba>> GetSlobodneSobeAsync(DateOnly datumOd, DateOnly datumDo)
        {
            return await ToListAsyncMethod.ToListAsync(_context.Sobe
                .Where(s => !s.Rezervacije.Any(r => r.Status != StatusRezervacije.Otkazana && r.DatumOd < datumDo && r.DatumDo > datumOd)));
        }
    }
}
