using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class Uloga
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public List<KorisnikUloga> KorisnikUloge { get; set; }
    }
}
