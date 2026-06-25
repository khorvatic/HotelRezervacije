using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
