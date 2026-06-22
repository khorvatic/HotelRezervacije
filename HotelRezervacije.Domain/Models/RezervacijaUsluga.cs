using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class RezervacijaUsluga
    {
        public int RezervacijaId { get; set; }
        public Rezervacija Rezervacija { get; set; }
        public int UslugaId { get; set; }
        public Usluga Usluga { get; set; }
    }
}
