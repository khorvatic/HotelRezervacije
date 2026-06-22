using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class Placanje
    {
        public int Id { get; set; }
        public decimal Iznos { get; set; }
        public Metoda MetodaPlacanja { get; set; }
        public Status StatusPlacanja { get; set; }
        public DateTime DatumPlacanja { get; set; }
        public int RezervacijaId { get; set; }
        public Rezervacija Rezervacija { get; set; }
    }

    public enum Metoda
    {
        Kartica, Gotovina, BankovniTransfer
    }
    public enum Status
    {
        NaCekanju, Placeno, Neuspjesno
    }

}
