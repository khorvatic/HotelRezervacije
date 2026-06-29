using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Exceptions
{
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message) { }
    }
}
