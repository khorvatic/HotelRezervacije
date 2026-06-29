using HotelRezervacije.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    }
}
