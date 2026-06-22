using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Hotel
{
    public class CreateHotelDto
    {
        public string Naziv { get; set; }
        public string Adresa { get; set; }
        public string Grad { get; set; }
        public string Opis { get; set; }
        public int BrojZvjezdica { get; set; }
    }
}
