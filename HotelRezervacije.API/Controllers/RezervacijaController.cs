using HotelRezervacije.API.Extensions;
using HotelRezervacije.Application.DTOs.Rezervacija;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class RezervacijaController : BaseApiController
    {
        private readonly IRezervacijaService _rezervacijaService;

        public RezervacijaController(IRezervacijaService rezervacijaService)
        {
            _rezervacijaService = rezervacijaService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RezervacijaDto>> GetById(int id)
        {
            var rezervacija = await _rezervacijaService.GetByIdAsync(id);
            if (rezervacija.KorisnikId != User.GetKorisnikId() && !User.IsInRole("Admin"))
                return StatusCode(403, new { message = "Nemate pravo pregledavati ovu rezervaciju" });

            return Ok(rezervacija);
        }

        [HttpGet("moje")]
        public async Task<ActionResult<IEnumerable<RezervacijaDto>>> GetMoje()
        {
            return Ok(await _rezervacijaService.GetByKorisnikAsync(User.GetKorisnikId()));
        }

        [HttpPost]
        public async Task<ActionResult<RezervacijaDto>> Create(CreateRezervacijaDto dto)
        {
            var created = await _rezervacijaService.CreateRezervacijaAsync(dto, User.GetKorisnikId());
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPost("{id}/otkazi")]
        public async Task<IActionResult> Otkazi(int id)
        {
            await _rezervacijaService.OtkaziRezervacijuAsync(id, User.GetKorisnikId());
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RezervacijaDto>> Update(int id, UpdateRezervacijaDto dto)
        {
            return Ok(await _rezervacijaService.UpdateRezervacijaAsync(id, dto, User.GetKorisnikId()));
        }
    }
}
