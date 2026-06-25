using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Soba
{
    public class SobaDto
    {
        public int Id { get; set; }
        public string BrojSobe { get; set; }
        public int Kat { get; set; }
        public int HotelId { get; set; }
        public string HotelNaziv { get; set; }
        public int TipSobeId { get; set; }
        public string TipSobeNaziv { get; set; }
        public decimal CijenaPoNoci { get; set; }
    }
}
