using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Hotel
{
    public class HotelDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Adresa { get; set; }
        public string Grad { get; set; }
        public string Opis { get; set; }
        public int BrojZvjezdica { get; set; }
    }
}
