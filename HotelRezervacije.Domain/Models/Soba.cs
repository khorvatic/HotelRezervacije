using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class Soba
    {
        public int Id { get; set; }
        public string BrojSobe { get; set; }
        public int Kat { get; set; }
        public int TipSobeId { get; set; }
        public TipSobe TipSobe { get; set; }
        public int HotelId { get; set; }
        public Hotel Hotel { get; set; }
        public List<Rezervacija> Rezervacije { get; set; }
    }
}
