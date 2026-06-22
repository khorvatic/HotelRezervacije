using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.TipSobe
{
    public class CreateTipSobeDto
    {
        public string Naziv { get; set; }
        public decimal CijenaPoNoci { get; set; }
        public int Kapacitet { get; set; }
    }
}
