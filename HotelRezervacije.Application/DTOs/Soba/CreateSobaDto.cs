using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Soba
{
    public class CreateSobaDto
    {
        public string BrojSobe { get; set; }
        public int Kat { get; set; }
        public int HotelId { get; set; }
        public int TipSobeId { get; set; }
    }
}
