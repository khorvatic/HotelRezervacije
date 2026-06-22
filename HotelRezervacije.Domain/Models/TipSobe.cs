using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace HotelRezervacije.Domain.Models
{
    public class TipSobe
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public decimal CijenaPoNoci { get; set; }
        public int Kapacitet { get; set; }
        public List<Soba> Sobe { get; set; }
    }
}
