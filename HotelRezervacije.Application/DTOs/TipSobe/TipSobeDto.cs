using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.TipSobe
{
    public class TipSobeDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public decimal CijenaPoNoci { get; set; }
        public int Kapacitet { get; set; }
    }
}
