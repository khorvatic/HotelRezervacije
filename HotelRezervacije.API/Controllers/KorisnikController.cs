using HotelRezervacije.API.Extensions;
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
            var created = await _korisnikService.RegisterAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<KorisnikDto>> GetById(int id)
        {
            var pozivateljId = User.GetKorisnikId();
            if (id != pozivateljId && !User.IsInRole("Admin"))
                return StatusCode(403, new { message = "Nemate pravo pregledavati podatke drugog korisnika" });

            return Ok(await _korisnikService.GetByIdAsync(id));
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<KorisnikDto>> Update(int id, UpdateKorisnikDto dto)
        {
            var pozivateljId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            return Ok(await _korisnikService.UpdateAsync(id, dto, pozivateljId));
        }
    }
}
