using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Recenzija
{
    public class UpdateRecenzijaDto
    {
        public int Ocjena { get; set; }
        public string Komentar { get; set; }
    }
}
