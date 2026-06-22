using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Placanje
{
    public class PlacanjeDto
    {
        public int Id { get; set; }
        public decimal Iznos { get; set; }
        public string MetodaPlacanja { get; set; }
        public string StatusPlacanja { get; set; }
        public DateTime DatumPlacanja { get; set; }
        public int RezervacijaId { get; set; }
    }
}
