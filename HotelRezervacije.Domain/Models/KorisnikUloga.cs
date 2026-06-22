using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class KorisnikUloga
    {
        public int KorisnikId { get; set; }
        public int UlogaId { get; set; }
        public Korisnik Korisnik { get; set; }
        public Uloga Uloga { get; set; }
    }
}
