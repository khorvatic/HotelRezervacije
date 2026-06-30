using HotelRezervacije.Application.DTOs.Soba;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    public class SobaController : BaseApiController
    {
        private readonly ISobaService _sobaService;

        public SobaController(ISobaService sobaService)
        {
            _sobaService = sobaService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SobaDto>> GetById(int id)
        {
            return Ok(await _sobaService.GetSobaByIdAsync(id));
        }

        [HttpGet("hotel/{hotelId}")]
        public async Task<ActionResult<IEnumerable<SobaDto>>> GetByHotel(int hotelId)
        {
            return Ok(_sobaService.GetSobeByHotelAsync(hotelId));
        }

        [HttpGet("slobodne")]
        public async Task<ActionResult<IEnumerable<SobaDto>>> GetSlobodne([FromQuery] DateOnly datumOd, [FromQuery] DateOnly datumDo)
        {
            if (datumDo < datumOd)
                return BadRequest(new { message = "DatumOd mora biti prije DatumDo" });

            return Ok(await _sobaService.GetSlobodneSobeAsync(datumOd, datumDo));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SobaDto>> Create(CreateSobaDto dto)
        {
            var created = await _sobaService.CreateSobaAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SobaDto>> Update(int id, CreateSobaDto dto)
        {
            return Ok(await _sobaService.UpdateSobaAsync(id, dto));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SobaDto>> Delete(int id)
        {
            await _sobaService.DeleteSobaAsync(id);
            return NoContent();
        }

    }
}
