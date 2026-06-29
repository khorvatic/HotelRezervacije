using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HotelRezervacije.Domain.Interfaces
{
    public interface IKorisnikRepository : IGenericRepository<Korisnik>
    {
        Task<Korisnik> GetByEmailAsync(string email);
        Task<Korisnik> GetByEmailWithRolesAsync(string email);
    }
}
