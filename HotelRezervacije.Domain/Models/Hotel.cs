using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class Hotel
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Adresa { get; set; }
        public string Grad { get; set; }
        public string Opis { get; set; }
        public int BrojZvjezdica { get; set; }
        public List<Soba> Sobe { get; set; }
        public List<Recenzija> Recenzije { get; set; }
    }
}
