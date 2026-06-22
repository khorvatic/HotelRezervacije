using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
namespace HotelRezervacije.Domain.Interfaces
{
    public interface ISobaRepository : IGenericRepository<Soba>
    {
        Task<IEnumerable<Soba>> GetSlobodneSobeAsync(DateOnly datumOd, DateOnly datumDo);
    }
}
