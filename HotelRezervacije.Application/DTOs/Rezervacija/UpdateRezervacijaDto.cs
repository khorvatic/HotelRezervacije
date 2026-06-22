using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Rezervacija
{
    public class UpdateRezervacijaDto
    {
        public DateOnly DatumOd { get; set; }
        public DateOnly DatumDo { get; set; }
    }
}
