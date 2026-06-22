using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Rezervacija
{
    public class RezervacijaDto
    {
        public int Id { get; set; }
        public DateOnly DatumOd { get; set; }
        public DateOnly DatumDo { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string Status { get; set; }
        public int KorisnikId { get; set; }
        public string KorisnikIme { get; set; }
        public string KorisnikPrezime { get; set; }
        public int SobaId { get; set; }
        public string BrojSobe { get; set; }
        public string HotelNaziv { get; set; }
        public decimal UkupanIznos { get; set; }
    }
}
