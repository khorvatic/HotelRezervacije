using HotelRezervacije.API.Extensions;
using HotelRezervacije.Application.DTOs.Placanje;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class PlacanjeController : BaseApiController
    {
        private readonly IPlacanjeService _placanjeService;

        public PlacanjeController(IPlacanjeService placanjeService)
        {
            _placanjeService = placanjeService;
        }

        [HttpPost]
        public async Task<ActionResult<PlacanjeDto>> Create(CreatePlacanjeDto dto)
        {
            var created = await _placanjeService.CreatePlacanjeAsync(dto, User.GetKorisnikId());
            return CreatedAtAction(nameof(GetByRezervacija), new { rezervacijaId = created.RezervacijaId }, created);
        }

        [HttpGet("rezervacija/{rezervacijaId}")]
        public async Task<ActionResult<PlacanjeDto>> GetByRezervacija(int rezervacijaId)
        {
            return Ok(await _placanjeService.GetByRezervacijaIdAsync(rezervacijaId, User.GetKorisnikId()));
        }
    }
}
