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
        Task<Soba> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Soba>> GetSobeByHotelAsync(int hotelId);
        Task<Soba> GetByBrojSobeAndHotelIdAsync(string brojSobe, int hotelId);
    }
}
