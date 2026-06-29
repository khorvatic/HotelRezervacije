using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.DTOs.Auth
{
    public class LoginDto
    {
        public string Email { get; set; }
        public string Lozinka { get; set; }
    }
}
