using HotelRezervacije.Application.DTOs.Hotel;
using HotelRezervacije.Application.Interfaces;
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
            try
            {
                return Ok(await _hotelService.GetByIdAsync(id));
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        public async Task<ActionResult<HotelDto>> Create(CreateHotelDto dto)
        {
            try
            {
                var created = await _hotelService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<HotelDto>> Update(int id, CreateHotelDto dto)
        {
            try
            {
                return Ok(await _hotelService.Replace(dto, id));
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _hotelService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
