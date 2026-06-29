using HotelRezervacije.Application.DTOs.Korisnik;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    public class KorisnikController : BaseApiController
    {
        private readonly IKorisnikService _korisnikService;

        public KorisnikController(IKorisnikService korisnikService)
        {
            _korisnikService = korisnikService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<KorisnikDto>> Register(CreateKorisnikDto dto)
        {
            try
            {
                var created = await _korisnikService.RegisterAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<KorisnikDto>> GetById(int id)
        {
            var pozivateljId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (id != pozivateljId && !User.IsInRole("Admin"))
                return StatusCode(403, new { message = "Nemate pravo pregledavati podatke drugog korisnika" });

            try
            {
                return Ok(await _korisnikService.GetByIdAsync(id));
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<KorisnikDto>> Update(int id, UpdateKorisnikDto dto)
        {
            var pozivateljId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            try { return Ok(await _korisnikService.UpdateAsync(id, dto, pozivateljId)); }
            catch (Exception ex) { return HandleException(ex); }
        }
    }
}
