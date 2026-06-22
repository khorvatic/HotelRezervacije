using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class Recenzija
    {
        public int Id { get; set; }
        public int Ocjena { get; set; }
        public string Komentar { get; set; }
        public DateOnly DatumKreiranja { get; set; }
        public int KorisnikId { get; set; }
        public Korisnik Korisnik { get; set; }
        public int HotelId { get; set; }
        public Hotel Hotel { get; set; }
    }
}
