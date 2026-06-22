using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Usluga
{
    public class UslugaDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public decimal Cijena { get; set; }
    }
}
