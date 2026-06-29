using HotelRezervacije.Application.DTOs.Auth;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    public class AuthController : BaseApiController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            try
            {
                return Ok(await _authService.LoginAsync(loginDto));
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
