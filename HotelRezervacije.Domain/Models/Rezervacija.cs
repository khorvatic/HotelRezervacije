using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class Rezervacija
    {
        public int Id { get; set; }
        public DateOnly DatumOd { get; set; }
        public DateOnly DatumDo { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public StatusRezervacije Status { get; set; }
        public int KorisnikId { get; set; }
        public Korisnik Korisnik { get; set; }
        public int SobaId { get; set; }
        public Soba Soba { get; set; }
        public Placanje Placanje { get; set; }
        public List<RezervacijaUsluga> RezervacijaUsluge { get; set; }
    }

    public enum StatusRezervacije
    {
        NaCekanju, Potvrdena, Otkazana, Zavrsena
    }

}
