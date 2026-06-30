using HotelRezervacije.API.Extensions;
using HotelRezervacije.Application.DTOs.Recenzija;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    public class RecenzijaController : BaseApiController
    {
        private readonly IRecenzijaService _recenzijaService;

        public RecenzijaController(IRecenzijaService recenzijaService)
        {
            _recenzijaService = recenzijaService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RecenzijaDto>> GetById(int id)
        {
            return Ok(await _recenzijaService.GetRecenzijaByIdAsync(id));
        }

        [HttpGet("hotel/{hotelId}")]
        public async Task<ActionResult<RecenzijaDto>> GetByHotel(int hotelId)
        {
            return Ok(await _recenzijaService.GetAllRecenzijeZaHotelAsync(hotelId));
        }

        [HttpGet("moje")]
        public async Task<ActionResult<RecenzijaDto>> GetMoje()
        {
            return Ok(await _recenzijaService.GetAllRecenzijeZaKorisnikaAsync(User.GetKorisnikId()));
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<RecenzijaDto>> Create(CreateRecenzijaDto dto)
        {
            var created = await _recenzijaService.CreateRecenzijaAsync(dto, User.GetKorisnikId());
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut]
        [Authorize]
        public async Task<ActionResult<RecenzijaDto>> Update(int id, UpdateRecenzijaDto dto)
        {
            return Ok(await _recenzijaService.UpdateRecenzijaAsync(id, dto, User.GetKorisnikId()));
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult<RecenzijaDto>> Delete(int id)
        {
            await _recenzijaService.DeleteRecenzijaAsync(id, User.GetKorisnikId());
            return NoContent();
        }
    }
}
