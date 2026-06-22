using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Recenzija
{
    public class CreateRecenzijaDto
    {
        public int HotelId { get; set; }
        public int Ocjena { get; set; }
        public string Komentar { get; set; }
    }
}
