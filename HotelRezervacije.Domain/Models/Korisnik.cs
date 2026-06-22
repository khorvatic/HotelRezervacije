namespace HotelRezervacije.Domain.Models
{
    public class Korisnik
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
        public string LozinkaHash { get; set; }
        public DateOnly DatumRegistracije { get; set; }
        public List<Rezervacija> Rezervacije { get; set; }
        public List<Recenzija> Recenzije { get; set; }
        public List<KorisnikUloga> KorisnikUloge { get; set; }
    }
}
