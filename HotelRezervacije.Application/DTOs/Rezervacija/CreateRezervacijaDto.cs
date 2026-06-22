using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Rezervacija
{
    public class CreateRezervacijaDto
    {
        public int SobaId { get; set; }
        public DateOnly DatumOd { get; set; }
        public DateOnly DatumDo { get; set; }
        public List<int> UslugaIds { get; set; }
    }
}
