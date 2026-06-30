using HotelRezervacije.Application.DTOs.Hotel;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    public class HotelController : BaseApiController
    {
        private readonly IHotelService _hotelService;

        public HotelController(IHotelService hotelService)        
        {
            _hotelService = hotelService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDto>>> GetAll()
        {
            return Ok(await _hotelService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HotelDto>> GetById(int id)
        {
            return Ok(await _hotelService.GetByIdAsync(id));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<HotelDto>> Create(CreateHotelDto dto)
        {
            var created = await _hotelService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<HotelDto>> Update(int id, CreateHotelDto dto)
        {
            return Ok(await _hotelService.Replace(dto, id));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _hotelService.DeleteAsync(id);
            return NoContent();
        }
    }
}
