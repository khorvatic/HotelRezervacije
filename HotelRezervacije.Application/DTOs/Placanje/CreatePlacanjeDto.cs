using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Placanje
{
    public class CreatePlacanjeDto
    {
        public string MetodaPlacanja { get; set; }
        public int RezervacijaId { get; set; }
    }
}
