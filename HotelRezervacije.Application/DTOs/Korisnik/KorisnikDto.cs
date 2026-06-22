using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Korisnik
{
    public class KorisnikDto
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
        public DateOnly DatumRegistracije { get; set; }
    }
}
